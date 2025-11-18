# ?? Guía Rápida de Git - Restaurant Reservation System

## ?? Configuración Inicial (Solo una vez)

### Verificar instalación de Git
```bash
git --version
```

### Configurar identidad
```bash
git config --global user.name "Tu Nombre"
git config --global user.email "tu.email@example.com"
```

### Verificar configuración
```bash
git config --list
```

## ?? Subir por Primera Vez a GitHub

### 1. Inicializar repositorio
```bash
git init
```

### 2. Agregar todos los archivos
```bash
git add .
```

### 3. Primer commit
```bash
git commit -m "Initial commit: Restaurant Reservation System"
```

### 4. Renombrar rama a main
```bash
git branch -M main
```

### 5. Conectar con GitHub
```bash
git remote add origin https://github.com/TU-USUARIO/RestaurantReservationSystem.git
```

### 6. Subir a GitHub
```bash
git push -u origin main
```

## ?? Trabajo Diario con Git

### Ver estado de archivos
```bash
git status
```

### Agregar archivos modificados
```bash
# Agregar todos
git add .

# Agregar archivo específico
git add archivo.cs

# Agregar carpeta
git add Controllers/
```

### Hacer commit
```bash
git commit -m "feat: agrega nueva funcionalidad de notificaciones"
```

### Subir cambios
```bash
git push
```

### Descargar cambios
```bash
git pull
```

## ?? Trabajar con Ramas

### Crear nueva rama
```bash
git checkout -b feature/nueva-funcionalidad
```

### Cambiar de rama
```bash
git checkout main
git checkout feature/nueva-funcionalidad
```

### Ver ramas
```bash
git branch
```

### Fusionar rama
```bash
# Estar en main
git checkout main
git merge feature/nueva-funcionalidad
```

### Eliminar rama
```bash
git branch -d feature/nueva-funcionalidad
```

### Subir rama al remoto
```bash
git push -u origin feature/nueva-funcionalidad
```

## ?? Tipos de Commits (Conventional Commits)

```bash
# Nueva característica
git commit -m "feat: agrega sistema de notificaciones por email"

# Corrección de bug
git commit -m "fix: corrige error en cálculo de disponibilidad"

# Documentación
git commit -m "docs: actualiza README con instrucciones de instalación"

# Estilos (formato, punto y coma, etc)
git commit -m "style: aplica formato a código del controlador"

# Refactorización
git commit -m "refactor: simplifica lógica de validación de reservas"

# Tests
git commit -m "test: agrega tests unitarios para ReservaService"

# Mantenimiento
git commit -m "chore: actualiza dependencias de NuGet"

# Performance
git commit -m "perf: optimiza consulta de reservas del mes"
```

## ?? Ver Historial

### Ver últimos commits
```bash
git log
git log --oneline
git log --graph --oneline --all
```

### Ver cambios en un archivo
```bash
git log -p archivo.cs
```

### Ver quién modificó cada línea
```bash
git blame archivo.cs
```

## ? Deshacer Cambios

### Descartar cambios en archivo
```bash
git checkout -- archivo.cs
```

### Deshacer último commit (mantener cambios)
```bash
git reset --soft HEAD~1
```

### Deshacer último commit (eliminar cambios)
```bash
git reset --hard HEAD~1
```

### Revertir commit específico
```bash
git revert <commit-hash>
```

## ??? Tags y Releases

### Crear tag
```bash
git tag -a v1.0.0 -m "Release version 1.0.0"
```

### Subir tag
```bash
git push origin v1.0.0
```

### Ver tags
```bash
git tag
```

## ?? Comandos Útiles

### Ver diferencias
```bash
# Ver cambios no guardados
git diff

# Ver cambios en staging
git diff --staged

# Comparar dos commits
git diff commit1 commit2
```

### Guardar cambios temporalmente
```bash
# Guardar cambios
git stash

# Ver stash guardados
git stash list

# Recuperar cambios
git stash pop

# Aplicar sin eliminar
git stash apply
```

### Limpiar archivos no rastreados
```bash
# Ver qué se eliminará
git clean -n

# Eliminar archivos
git clean -f

# Eliminar archivos y carpetas
git clean -fd
```

## ?? Solución de Problemas Comunes

### Conflictos al hacer pull
```bash
# 1. Hacer pull
git pull

# 2. Resolver conflictos en los archivos marcados
# 3. Marcar como resueltos
git add archivo-con-conflicto.cs

# 4. Completar el merge
git commit -m "merge: resuelve conflictos"
```

### Olvidé agregar algo al último commit
```bash
git add archivo-olvidado.cs
git commit --amend --no-edit
```

### Cambiar mensaje del último commit
```bash
git commit --amend -m "Nuevo mensaje"
```

### Desconectar de un repositorio remoto
```bash
git remote remove origin
```

### Ver URL del repositorio remoto
```bash
git remote -v
```

### Cambiar URL del repositorio remoto
```bash
git remote set-url origin https://github.com/nuevo-usuario/nuevo-repo.git
```

## ?? Ver Estadísticas

### Resumen de cambios
```bash
git shortlog -sn
```

### Estadísticas del repositorio
```bash
git log --stat
```

### Ver contribuidores
```bash
git shortlog -sn --all
```

## ?? Trabajar con .gitignore

### Ignorar archivo ya rastreado
```bash
# 1. Agregar al .gitignore
# 2. Eliminar del índice de Git
git rm --cached archivo.cs

# 3. Commit
git commit -m "chore: actualiza .gitignore"
```

### Verificar qué archivos se ignoran
```bash
git status --ignored
```

## ?? Recursos Adicionales

- [Documentación oficial de Git](https://git-scm.com/doc)
- [GitHub Docs](https://docs.github.com)
- [Conventional Commits](https://www.conventionalcommits.org)
- [Git Cheat Sheet](https://education.github.com/git-cheat-sheet-education.pdf)

## ?? Tips y Buenas Prácticas

1. **Commits pequeños y frecuentes**: Mejor muchos commits pequeños que uno grande
2. **Mensajes descriptivos**: Explica QUÉ y POR QUÉ, no CÓMO
3. **No commitear secretos**: Nunca subas contraseñas, API keys, etc
4. **Usar ramas**: Desarrolla features en ramas separadas
5. **Pull antes de push**: Siempre actualiza antes de subir cambios
6. **Revisar antes de commit**: Usa `git diff` antes de hacer commit
7. **Mantener .gitignore actualizado**: Ignora archivos temporales y generados

---

**¡Feliz codificación! ??**
