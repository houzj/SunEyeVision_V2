
uint FUN_180002940(int param_1,longlong param_2)

{
  int iVar1;
  uint uVar2;
  
  if ((param_2 == 0) || (param_1 == 0)) {
    uVar2 = 0xcb110001;
  }
  else {
    iVar1 = ProcessIdToSessionId();
    uVar2 = ~-(uint)(iVar1 != 0) & 0xcb111000;
  }
  return uVar2;
}

