from http.server import HTTPServer, BaseHTTPRequestHandler
from urllib.request import Request, urlopen
import json

class ProxyHandler(BaseHTTPRequestHandler):
    def do_OPTIONS(self):
        self.send_response(200)
        self.send_header('Access-Control-Allow-Origin', '*')
        self.send_header('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE, OPTIONS')
        self.send_header('Access-Control-Allow-Headers', 'Content-Type, Authorization')
        self.end_headers()
    
    def do_GET(self):
        if self.path == '/' or self.path.endswith('.html') or self.path.endswith('.js'):
            try:
                if self.path == '/':
                    filepath = 'index.html'
                else:
                    filepath = self.path[1:]
                
                with open(filepath, 'rb') as f:
                    content = f.read()
                
                self.send_response(200)
                if filepath.endswith('.js'):
                    self.send_header('Content-Type', 'text/javascript')
                else:
                    self.send_header('Content-Type', 'text/html')
                self.send_header('Access-Control-Allow-Origin', '*')
                self.end_headers()
                self.wfile.write(content)
            except FileNotFoundError:
                self.send_error(404, 'File not found')
        else:
            service_map = {
                '/api/user': 'http://127.0.0.1:5001',
                '/api/call': 'http://127.0.0.1:5004',
                '/api/tariff': 'http://127.0.0.1:5003'
            }
            
            target_url = None
            for prefix, base_url in service_map.items():
                if self.path.startswith(prefix):
                    target_url = base_url + self.path
                    break
            
            if target_url:
                try:
                    req = Request(target_url, headers={'User-Agent': 'Mozilla/5.0'})
                    response = urlopen(req)
                    content = response.read()
                    
                    self.send_response(200)
                    self.send_header('Content-Type', 'application/json')
                    self.send_header('Access-Control-Allow-Origin', '*')
                    self.end_headers()
                    self.wfile.write(content)
                except Exception as e:
                    self.send_error(500, str(e))
            else:
                self.send_error(404, 'Not Found')
    
    def do_POST(self):
        content_length = int(self.headers['Content-Length'])
        post_data = self.read(content_length)
        
        service_map = {
            '/api/user': 'http://127.0.0.1:5001',
            '/api/call': 'http://127.0.0.1:5004',
            '/api/tariff': 'http://127.0.0.1:5003'
        }
        
        target_url = None
        for prefix, base_url in service_map.items():
            if self.path.startswith(prefix):
                target_url = base_url + self.path
                break
        
        if target_url:
            try:
                req = Request(
                    target_url, 
                    data=post_data,
                    headers={
                        'Content-Type': 'application/json',
                        'User-Agent': 'Mozilla/5.0'
                    },
                    method='POST'
                )
                response = urlopen(req)
                content = response.read()
                
                self.send_response(200)
                self.send_header('Content-Type', 'application/json')
                self.send_header('Access-Control-Allow-Origin', '*')
                self.end_headers()
                self.wfile.write(content)
            except Exception as e:
                self.send_error(500, str(e))
        else:
            self.send_error(404, 'Not Found')

if __name__ == '__main__':
    server = HTTPServer(('localhost', 8080), ProxyHandler)
    print('Прокси-сервер запущен на http://localhost:8080')
    print('Нажми Ctrl+C для остановки')
    server.serve_forever()