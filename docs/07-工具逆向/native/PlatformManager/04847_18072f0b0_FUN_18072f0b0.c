
longlong FUN_18072f0b0(longlong param_1,undefined4 param_2,undefined1 param_3,longlong *param_4,
                      undefined8 param_5)

{
  int iVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined8 uStack_48;
  undefined4 auStack_40 [2];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 uStack_28;
  
  uStack_48 = 0xfffffffffffffffe;
  puVar6 = (undefined8 *)0x0;
  uStack_50 = 0;
  lStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_38 = 0;
  uStack_34 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  auStack_40[0] = param_2;
  lVar4 = FUN_18072e5c0(0,auStack_40);
  FUN_18072e8c0(param_1,&lStack_68,0,lVar4 + 0x20,lVar4);
  lVar4 = lStack_68;
  *(undefined8 *)(lStack_68 + 0x38) = param_5;
  if ((char)uStack_60 != '\0') {
    *(undefined1 *)(lStack_68 + 0x30) = param_3;
    *(undefined1 *)(lStack_68 + 0x31) = 1;
    if (*(longlong *)(param_1 + 0x10) == 0) {
      puVar5 = (undefined8 *)func_0x000180745d1e(0x18);
      if (puVar5 != (undefined8 *)0x0) {
        *puVar5 = 0;
        puVar5[1] = 0;
        puVar5[2] = 0;
        puVar6 = puVar5;
      }
    }
    else {
      puVar6 = (undefined8 *)FUN_18072bc30(*(longlong *)(param_1 + 0x10),0);
    }
    *(undefined8 **)(lVar4 + 0x28) = puVar6;
  }
  lVar7 = *(longlong *)(lVar4 + 0x28);
  piVar2 = *(int **)(lVar7 + 0x10);
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(lVar7 + 8);
    if (iVar1 < *piVar2) {
      lVar3 = *(longlong *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(lVar7 + 8) = iVar1 + 1;
      if (lVar3 != 0) {
        return lVar3;
      }
    }
  }
  lVar7 = (**(code **)(*param_4 + 0x10))(param_4,*(undefined8 *)(param_1 + 0x10));
  lVar4 = *(longlong *)(lVar4 + 0x28);
  piVar2 = *(int **)(lVar4 + 0x10);
  if (piVar2 != (int *)0x0) {
    iVar1 = *piVar2;
    if (iVar1 < *(int *)(lVar4 + 0xc)) {
      if (*(int *)(lVar4 + 8) < iVar1) {
        *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar2 + (longlong)*(int *)(lVar4 + 8) * 2 + 2);
      }
      *(longlong *)(piVar2 + (longlong)*(int *)(lVar4 + 8) * 2 + 2) = lVar7;
      *(int *)(lVar4 + 8) = *(int *)(lVar4 + 8) + 1;
      **(int **)(lVar4 + 0x10) = **(int **)(lVar4 + 0x10) + 1;
      return lVar7;
    }
  }
  FUN_18072bcb0(lVar4,lVar7);
  return lVar7;
}

