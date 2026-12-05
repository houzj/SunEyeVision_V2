
longlong * FUN_18011be80(longlong *param_1,longlong *param_2,uint *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  code *pcVar5;
  longlong lVar6;
  longlong *plVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong lVar11;
  ulonglong uVar12;
  
  uVar12 = (((((ulonglong)(byte)*param_3 ^ 0xcbf29ce484222325) * 0x100000001b3 ^
             (ulonglong)*(byte *)((longlong)param_3 + 1)) * 0x100000001b3 ^
            (ulonglong)*(byte *)((longlong)param_3 + 2)) * 0x100000001b3 ^
           (ulonglong)*(byte *)((longlong)param_3 + 3)) * 0x100000001b3;
  uVar8 = param_1[5];
  uVar12 = (uVar12 >> 0x20 ^ uVar12) & uVar8;
  if ((ulonglong)param_1[6] <= uVar12) {
    uVar8 = uVar8 >> 1;
    uVar12 = uVar12 + (-1 - uVar8);
  }
  plVar7 = (longlong *)*param_1;
  lVar11 = uVar12 * 0x10;
  plVar1 = *(longlong **)(param_1[2] + lVar11);
  plVar10 = plVar7;
  if (plVar1 != plVar7) {
    plVar10 = (longlong *)**(undefined8 **)(param_1[2] + 8 + lVar11);
  }
  if (plVar10 != plVar1) {
    uVar8 = (ulonglong)*param_3;
    do {
      plVar10 = (longlong *)plVar10[1];
      if (*(uint *)(plVar10 + 2) == *param_3) {
        *param_2 = (longlong)plVar10;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (plVar10 != plVar1);
  }
  lVar2 = *plVar7;
  lVar6 = FUN_18011ca20(uVar8,lVar2,*(undefined8 *)(lVar2 + 8),param_3);
  if (param_1[1] != 0xaaaaaaaaaaaaaa9) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar2 + 8) = lVar6;
    **(longlong **)(lVar6 + 8) = lVar6;
    puVar3 = *(undefined8 **)*param_1;
    plVar7 = (longlong *)*puVar3;
    if (plVar10 != plVar7) {
      *(longlong **)puVar3[1] = plVar7;
      *(longlong **)plVar7[1] = plVar10;
      *(undefined8 **)plVar10[1] = puVar3;
      lVar2 = plVar10[1];
      plVar10[1] = plVar7[1];
      plVar7[1] = puVar3[1];
      puVar3[1] = lVar2;
    }
    puVar9 = (undefined8 *)(param_1[2] + lVar11);
    if ((longlong *)*puVar9 == (longlong *)*param_1) {
      *puVar9 = puVar3;
      *(undefined8 **)(param_1[2] + 8 + lVar11) = puVar3;
    }
    else if ((longlong *)*puVar9 == plVar10) {
      *puVar9 = puVar3;
    }
    else {
      puVar4 = *(undefined8 **)puVar9[1];
      puVar9[1] = puVar4;
      if (puVar4 != puVar3) {
        *(undefined8 *)(param_1[2] + 8 + lVar11) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar11) + 8);
      }
    }
    FUN_18011c2b0(param_1);
    *param_2 = (longlong)puVar3;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  std::_Xlength_error("list<T> too long");
  pcVar5 = (code *)swi(3);
  plVar7 = (longlong *)(*pcVar5)();
  return plVar7;
}

