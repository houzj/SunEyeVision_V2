
undefined8 * FUN_1801ddf80(longlong param_1,uint param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  ldiv_t lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  int iVar10;
  int local_res18;
  
  plVar3 = DAT_1802b1910;
  if (DAT_1802b1910 != (longlong *)0x0) {
    lVar4 = ldiv(((uint)param_1 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
    local_res18 = lVar4.quot;
    iVar7 = lVar4.rem * 0x41a7 + local_res18 * -0xb14;
    if (iVar7 < 0) {
      iVar7 = iVar7 + 0x7fffffff;
    }
    lVar4 = ldiv((param_2 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
    local_res18 = lVar4.quot;
    iVar10 = lVar4.rem * 0x41a7 + local_res18 * -0xb14;
    if (iVar10 < 0) {
      iVar10 = iVar10 + 0x7fffffff;
    }
    uVar8 = (longlong)iVar7 * 0xffff + (longlong)iVar10 & plVar3[5];
    if ((ulonglong)plVar3[6] <= uVar8) {
      uVar8 = uVar8 + (-1 - ((ulonglong)plVar3[5] >> 1));
    }
    lVar1 = plVar3[2];
    puVar2 = (undefined8 *)*plVar3;
    puVar5 = *(undefined8 **)(lVar1 + uVar8 * 0x10);
    while( true ) {
      puVar9 = puVar2;
      if (*(undefined8 **)(lVar1 + uVar8 * 0x10) != puVar2) {
        puVar9 = (undefined8 *)**(undefined8 **)(lVar1 + uVar8 * 0x10 + 8);
      }
      puVar6 = puVar2;
      if (puVar5 == puVar9) goto LAB_1801de0ad;
      if ((puVar5[2] == param_1) && (*(uint *)(puVar5 + 3) == param_2)) break;
      puVar5 = (undefined8 *)*puVar5;
    }
    if ((param_1 != puVar5[2]) || (puVar6 = puVar5, param_2 != *(uint *)(puVar5 + 3))) {
      puVar6 = puVar2;
    }
LAB_1801de0ad:
    if (puVar6 != puVar2) {
      return puVar6 + 4;
    }
  }
  return (undefined8 *)0x0;
}

