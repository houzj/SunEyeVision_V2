
longlong * FUN_1806ba760(longlong *param_1,longlong *param_2,uint *param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  code *pcVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  int iVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong lVar12;
  int iStackX_8;
  
  uVar5 = ldiv((*param_3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d,param_3,param_4,0xfffffffffffffffe);
  iStackX_8 = (int)uVar5;
  iVar8 = (int)((ulonglong)uVar5 >> 0x20) * 0x41a7 + iStackX_8 * -0xb14;
  if (iVar8 < 0) {
    iVar8 = iVar8 + 0x7fffffff;
  }
  uVar9 = (longlong)iVar8 & param_1[5];
  if ((ulonglong)param_1[6] <= uVar9) {
    uVar9 = uVar9 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  plVar7 = (longlong *)*param_1;
  lVar12 = uVar9 * 0x10;
  lVar1 = param_1[2];
  plVar11 = plVar7;
  if (*(longlong **)(lVar1 + lVar12) != plVar7) {
    plVar11 = (longlong *)**(undefined8 **)(lVar1 + 8 + lVar12);
  }
  if (plVar11 != *(longlong **)(lVar1 + lVar12)) {
    do {
      plVar11 = (longlong *)plVar11[1];
      if (plVar11[2] == *(longlong *)param_3) {
        *param_2 = (longlong)plVar11;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (plVar11 != *(longlong **)(lVar1 + uVar9 * 0x10));
  }
  lVar1 = *plVar7;
  lVar6 = FUN_1806ba1c0(param_1,lVar1,*(undefined8 *)(lVar1 + 8),param_3);
  if (param_1[1] != 0x7fffffffffffffe) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar1 + 8) = lVar6;
    **(longlong **)(lVar6 + 8) = lVar6;
    puVar2 = *(undefined8 **)*param_1;
    plVar7 = (longlong *)*puVar2;
    if (plVar11 != plVar7) {
      *(longlong **)puVar2[1] = plVar7;
      *(longlong **)plVar7[1] = plVar11;
      *(undefined8 **)plVar11[1] = puVar2;
      lVar1 = plVar11[1];
      plVar11[1] = plVar7[1];
      plVar7[1] = puVar2[1];
      puVar2[1] = lVar1;
    }
    puVar10 = (undefined8 *)(param_1[2] + lVar12);
    if ((longlong *)*puVar10 == (longlong *)*param_1) {
      *puVar10 = puVar2;
      *(undefined8 **)(param_1[2] + 8 + lVar12) = puVar2;
    }
    else if ((longlong *)*puVar10 == plVar11) {
      *puVar10 = puVar2;
    }
    else {
      puVar3 = *(undefined8 **)puVar10[1];
      puVar10[1] = puVar3;
      if (puVar3 != puVar2) {
        *(undefined8 *)(param_1[2] + 8 + lVar12) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar12) + 8);
      }
    }
    FUN_1806bf2a0(param_1);
    *param_2 = (longlong)puVar2;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
  pcVar4 = (code *)swi(3);
  plVar7 = (longlong *)(*pcVar4)();
  return plVar7;
}

