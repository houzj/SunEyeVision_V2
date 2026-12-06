
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072bf00(longlong param_1,longlong param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [4];
  undefined4 uStack_74;
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_74 = 0;
  plVar5 = (longlong *)FUN_18072d200();
  lVar2 = *plVar5;
  piVar3 = *(int **)(lVar2 + 0x10);
  if (piVar3 != (int *)0x0) {
    iVar1 = *(int *)(lVar2 + 8);
    if ((iVar1 < *piVar3) &&
       (lVar4 = *(longlong *)(piVar3 + (longlong)iVar1 * 2 + 2), *(int *)(lVar2 + 8) = iVar1 + 1,
       lVar4 != 0)) goto code_r0x00018072c03b;
  }
  if (*(int *)(*plVar5 + 8) == 0) {
    plVar6 = (longlong *)(**(code **)(*param_3 + 8))(param_3,*(undefined8 *)(param_2 + 0x68));
    if (plVar6 == (longlong *)0x0) {
      auStack_78[0] = 0;
      uVar7 = func_0x0001806e5510(auStack_68,3,&UNK_180771850,0x109);
      uStack_74 = 1;
      uVar7 = FUN_1806e5700(uVar7,&UNK_180771898);
      func_0x0001806e5630(auStack_78,uVar7);
      FUN_1806e55d0(auStack_68);
    }
  }
  else {
    plVar6 = *(longlong **)(*(longlong *)(*plVar5 + 0x10) + 8);
  }
  uVar7 = (**(code **)(*plVar6 + 0x10))(plVar6,*(undefined8 *)(param_1 + 0x10));
  lVar2 = *plVar5;
  piVar3 = *(int **)(lVar2 + 0x10);
  if (piVar3 != (int *)0x0) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)(lVar2 + 0xc)) {
      if (*(int *)(lVar2 + 8) < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2);
      }
      *(undefined8 *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2) = uVar7;
      *(int *)(lVar2 + 8) = *(int *)(lVar2 + 8) + 1;
      **(int **)(lVar2 + 0x10) = **(int **)(lVar2 + 0x10) + 1;
      goto code_r0x00018072c03b;
    }
  }
  FUN_18072bcb0(lVar2,uVar7);
code_r0x00018072c03b:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

