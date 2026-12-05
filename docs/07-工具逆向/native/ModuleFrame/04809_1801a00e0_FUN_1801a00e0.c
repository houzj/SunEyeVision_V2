
int FUN_1801a00e0(longlong param_1,longlong *param_2)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  longlong *plVar5;
  
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  iVar1 = DAT_180210634;
  iVar4 = 1;
  if (*(uint *)(param_1 + 0x38) < 0x80) {
    iVar2 = 1;
  }
  else {
    iVar2 = FUN_1801a6f90();
  }
  plVar5 = (longlong *)(**(code **)(*plVar5 + 0xd0))(plVar5,param_2,param_1,0);
  uVar3 = (**(code **)(*plVar5 + 0x58))(plVar5);
  if (0x7f < uVar3) {
    iVar4 = FUN_1801a6f90(uVar3);
  }
  return iVar4 + uVar3 + iVar1 + iVar2;
}

