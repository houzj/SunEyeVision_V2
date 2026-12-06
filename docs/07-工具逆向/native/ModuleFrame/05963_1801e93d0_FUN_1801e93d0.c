
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint FUN_1801e93d0(undefined8 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  uint uVar1;
  int iVar2;
  
  iVar2 = 1;
  if ((param_2 == 0) && (DAT_1802b1f94 == 0)) {
    _DAT_1802a6244 = 0xffffffff;
    return 0;
  }
  _DAT_1802a6244 = param_2;
  if (param_2 - 1U < 2) {
    if (DAT_18021a030 != (code *)0x0) {
      iVar2 = (*DAT_18021a030)();
    }
    if (iVar2 == 0) {
      _DAT_1802a6244 = 0xffffffff;
      return 0;
    }
    iVar2 = _CRT_INIT(param_1,param_2,param_3,param_4,iVar2);
    if (iVar2 == 0) {
      _DAT_1802a6244 = 0xffffffff;
      return 0;
    }
  }
  uVar1 = FUN_180083090(param_1,param_2,param_3,param_4,iVar2);
  if ((param_2 == 1) && (uVar1 == 0)) {
    FUN_180083090(param_1,0,param_3,param_4,0);
    _CRT_INIT(param_1,0,param_3);
    if (DAT_18021a030 != (code *)0x0) {
      (*DAT_18021a030)(param_1,0,param_3);
    }
  }
  if ((param_2 == 0) || (param_2 == 3)) {
    iVar2 = _CRT_INIT(param_1,param_2,param_3);
    uVar1 = -(uint)(iVar2 != 0) & uVar1;
    if ((uVar1 != 0) && (DAT_18021a030 != (code *)0x0)) {
      uVar1 = (*DAT_18021a030)(param_1,param_2,param_3,param_4,uVar1);
    }
  }
  _DAT_1802a6244 = 0xffffffff;
  return uVar1;
}

