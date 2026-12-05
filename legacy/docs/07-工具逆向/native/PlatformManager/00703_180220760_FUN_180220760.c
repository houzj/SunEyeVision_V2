
/* WARNING: Instruction at (ram,0x000180220682) overlaps instruction at (ram,0x000180220680)
    */

ulonglong FUN_180220760(void)

{
  byte bVar1;
  ulonglong uVar2;
  char cVar3;
  char cVar4;
  
  bVar1 = func_0x0001802ed9e4();
  cVar4 = '\0';
  cVar3 = (char)(bVar1 | 0x24) < '\0';
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  uVar2 = func_0x000180220360();
  if (cVar4 != cVar3) {
    uVar2 = uVar2 & 0xffffffffffffff08;
  }
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  return uVar2;
}

