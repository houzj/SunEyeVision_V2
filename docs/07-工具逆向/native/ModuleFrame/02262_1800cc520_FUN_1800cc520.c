
undefined8 FUN_1800cc520(undefined8 param_1,longlong *param_2,longlong param_3)

{
  ushort uVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  if (*param_2 == 0) {
    return 0xe0000001;
  }
  uVar3 = FUN_1800f8ac0(*param_2,param_3);
  if ((int)uVar3 == 0) {
    iVar2 = *(int *)(*param_2 + 0x74);
    *(uint *)(param_3 + 0x10) = *(uint *)(param_3 + 0x10) | 2;
    *(uint *)(param_3 + 0x1c) = (iVar2 != 1) + 1;
    uVar3 = *(undefined8 *)(*param_2 + 0x78);
    lVar4 = FUN_1800073a0(param_3);
    *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 1;
    *(undefined8 *)(lVar4 + 0x18) = uVar3;
    uVar1 = *(ushort *)(*param_2 + 0x80);
    lVar4 = FUN_1800073a0(param_3);
    *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 2;
    *(uint *)(lVar4 + 0x20) = (uint)uVar1;
    *(uint *)(param_3 + 0x10) = *(uint *)(param_3 + 0x10) | 0x80;
    uVar3 = 0;
    *(undefined4 *)(param_3 + 0x58) = 0;
  }
  return uVar3;
}

