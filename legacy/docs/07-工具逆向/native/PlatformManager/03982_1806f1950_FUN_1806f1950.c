
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1806f1950(longlong param_1,longlong *param_2)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  longlong *plVar5;
  
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  iVar1 = _UNK_180769314;
  iVar4 = 1;
  if (*(uint *)(param_1 + 0x38) < 0x80) {
    iVar2 = 1;
  }
  else {
    iVar2 = func_0x0001806f88b0();
  }
  plVar5 = (longlong *)(**(code **)(*plVar5 + 0xd0))(plVar5,param_2,param_1,0);
  uVar3 = (**(code **)(*plVar5 + 0x58))(plVar5);
  if (0x7f < uVar3) {
    iVar4 = func_0x0001806f88b0(uVar3);
  }
  return iVar4 + uVar3 + iVar1 + iVar2;
}

