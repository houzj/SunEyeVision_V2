
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint FUN_1807463ac(undefined8 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  uint uVar1;
  int iVar2;
  
  iVar2 = 1;
  if ((param_2 == 0) && (iRam0000000180879134 == 0)) {
    iRam0000000180855a00 = 0xffffffff;
    return 0;
  }
  iRam0000000180855a00 = param_2;
  if (param_2 - 1U < 2) {
    if (_UNK_1807c53e0 != (code *)0x0) {
      iVar2 = (*_UNK_1807c53e0)();
    }
    if (iVar2 == 0) {
      iRam0000000180855a00 = 0xffffffff;
      return 0;
    }
    iVar2 = FUN_180746120(param_1,param_2,param_3,param_4,iVar2);
    if (iVar2 == 0) {
      iRam0000000180855a00 = 0xffffffff;
      return 0;
    }
  }
  uVar1 = FUN_1807468dc(param_1,param_2,param_3,param_4,iVar2);
  if ((param_2 == 1) && (uVar1 == 0)) {
    FUN_1807468dc(param_1,0,param_3,param_4,0);
    FUN_180746120(param_1,0,param_3);
    if (_UNK_1807c53e0 != (code *)0x0) {
      (*_UNK_1807c53e0)(param_1,0,param_3);
    }
  }
  if ((param_2 == 0) || (param_2 == 3)) {
    iVar2 = FUN_180746120(param_1,param_2,param_3);
    uVar1 = -(uint)(iVar2 != 0) & uVar1;
    if ((uVar1 != 0) && (_UNK_1807c53e0 != (code *)0x0)) {
      uVar1 = (*_UNK_1807c53e0)(param_1,param_2,param_3,param_4,uVar1);
    }
  }
  iRam0000000180855a00 = 0xffffffff;
  return uVar1;
}

