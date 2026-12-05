
int FUN_1801855d0(undefined8 param_1)

{
  longlong lVar1;
  int iVar2;
  int iStack_c;
  
  lVar1 = lRam000000018085df50;
  iStack_c = 0;
  if (lRam000000018085df50 != 0) {
    while (iVar2 = func_0x000180002d0c(lVar1 + 0x40,1,0), iVar2 == 1) {
      Sleep(0);
    }
    iStack_c = FUN_1801856a0(lVar1 + 0x28,param_1);
    func_0x000180002d04(lVar1 + 0x40,0);
    if (iStack_c == 0) {
      FUN_1801857b0(lVar1);
    }
  }
  return iStack_c;
}

