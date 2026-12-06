
longlong * FUN_1800822b0(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  code *pcVar5;
  longlong lVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  
  lVar6 = FUN_180081c40(param_1,param_3);
  plVar8 = (longlong *)*param_1;
  lVar6 = lVar6 * 0x10;
  plVar1 = *(longlong **)(lVar6 + param_1[2]);
  plVar10 = plVar8;
  if (plVar1 != plVar8) {
    plVar10 = (longlong *)**(undefined8 **)(lVar6 + 8 + param_1[2]);
  }
  if (plVar10 != plVar1) {
    do {
      plVar10 = (longlong *)plVar10[1];
      if (plVar10[2] == *param_3) {
        *param_2 = (longlong)plVar10;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (plVar10 != plVar1);
  }
  lVar2 = *plVar8;
  lVar7 = FUN_180082b20(plVar1,lVar2,*(undefined8 *)(lVar2 + 8),param_3);
  if (param_1[1] != 0xaaaaaaaaaaaaaa9) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar2 + 8) = lVar7;
    **(longlong **)(lVar7 + 8) = lVar7;
    puVar3 = *(undefined8 **)*param_1;
    plVar8 = (longlong *)*puVar3;
    if (plVar10 != plVar8) {
      *(longlong **)puVar3[1] = plVar8;
      *(longlong **)plVar8[1] = plVar10;
      *(undefined8 **)plVar10[1] = puVar3;
      lVar2 = plVar10[1];
      plVar10[1] = plVar8[1];
      plVar8[1] = puVar3[1];
      puVar3[1] = lVar2;
    }
    puVar9 = (undefined8 *)(param_1[2] + lVar6);
    if ((longlong *)*puVar9 == (longlong *)*param_1) {
      *puVar9 = puVar3;
      *(undefined8 **)(lVar6 + 8 + param_1[2]) = puVar3;
    }
    else if ((longlong *)*puVar9 == plVar10) {
      *puVar9 = puVar3;
    }
    else {
      puVar4 = *(undefined8 **)puVar9[1];
      puVar9[1] = puVar4;
      if (puVar4 != puVar3) {
        *(undefined8 *)(param_1[2] + 8 + lVar6) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar6) + 8);
      }
    }
    FUN_180082430(param_1);
    *param_2 = (longlong)puVar3;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  std::_Xlength_error("list<T> too long");
  pcVar5 = (code *)swi(3);
  plVar8 = (longlong *)(*pcVar5)();
  return plVar8;
}

