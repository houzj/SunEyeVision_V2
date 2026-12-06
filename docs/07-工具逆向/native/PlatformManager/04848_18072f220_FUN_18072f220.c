
undefined8 FUN_18072f220(longlong param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined8 uStack_48;
  undefined4 auStack_40 [2];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined *puStack_30;
  undefined8 uStack_28;
  
  uStack_48 = 0xfffffffffffffffe;
  puVar6 = (undefined8 *)0x0;
  uStack_50 = 0;
  lStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_38 = 0;
  uStack_34 = 0;
  puStack_30 = (undefined *)0x0;
  uStack_28 = 0;
  auStack_40[0] = param_2;
  lVar4 = FUN_18072e5c0(0,auStack_40);
  FUN_18072e8c0(param_1,&lStack_68,0,lVar4 + 0x20,lVar4);
  lVar4 = lStack_68;
  *(undefined8 *)(lStack_68 + 0x38) = param_4;
  if ((char)uStack_60 != '\0') {
    *(undefined1 *)(lStack_68 + 0x30) = param_3;
    *(undefined1 *)(lStack_68 + 0x31) = 1;
    *(undefined1 *)(lStack_68 + 0x33) = 0;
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
      puVar6 = (undefined8 *)FUN_18072e520(*(longlong *)(param_1 + 0x10),0);
    }
    *(undefined8 **)(lVar4 + 0x28) = puVar6;
  }
  puVar6 = *(undefined8 **)(lVar4 + 0x28);
  piVar2 = (int *)puVar6[2];
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(puVar6 + 1);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(puVar6 + 1) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)((longlong)puVar6 + 0xc)))
    goto code_r0x0001805784e3;
  }
  puStack_30 = &UNK_1805784e3;
  func_0x0001806f5760(puVar6,*(int *)((longlong)puVar6 + 0xc) + 1);
code_r0x0001805784e3:
  *(int *)puVar6[2] = *(int *)puVar6[2] + 1;
  puStack_30 = &UNK_1805784f1;
  uVar3 = FUN_180578400(*puVar6);
  *(undefined8 *)(puVar6[2] + 8 + (longlong)*(int *)(puVar6 + 1) * 8) = uVar3;
  *(int *)(puVar6 + 1) = *(int *)(puVar6 + 1) + 1;
  return uVar3;
}

