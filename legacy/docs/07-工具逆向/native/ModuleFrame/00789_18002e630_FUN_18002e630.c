
longlong FUN_18002e630(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  longlong *plVar12;
  
  lVar1 = FUN_1800277e0(param_1 + 1000);
  lVar7 = *(longlong *)(param_1 + 0x500) - *(longlong *)(param_1 + 0x4f8);
  lVar2 = lVar7 * 0x4924924924924925;
  lVar7 = lVar7 / 0x70;
  if (lVar7 != 0) {
    lVar10 = 0;
    lVar11 = 0;
    do {
      *(int *)(lVar11 + 0x50 + *(longlong *)(param_1 + 0x4f8)) = (int)lVar1;
      plVar12 = (longlong *)(*(longlong *)(param_1 + 0x670) + lVar10);
      lVar3 = (**(code **)(*plVar12 + 0x20))(plVar12);
      lVar4 = (**(code **)(plVar12[0xc] + 0x20))(plVar12 + 0xc);
      lVar5 = (**(code **)(plVar12[0x1d] + 0x20))();
      lVar9 = 0;
      lVar2 = (plVar12[0x2b] - plVar12[0x2a]) / 0xa0;
      if (lVar2 != 0) {
        lVar8 = 0;
        do {
          lVar6 = FUN_18002cf30(plVar12[0x2a] + lVar8);
          lVar8 = lVar8 + 0xa0;
          lVar9 = lVar9 + lVar6;
          lVar2 = lVar2 + -1;
        } while (lVar2 != 0);
      }
      lVar8 = (**(code **)(plVar12[0x2d] + 0x20))();
      lVar2 = (**(code **)(plVar12[0x3a] + 0x20))();
      lVar11 = lVar11 + 0x70;
      lVar2 = lVar2 + lVar3 + lVar4 + lVar5 + lVar8 + lVar9;
      lVar10 = lVar10 + 0x220;
      lVar1 = lVar1 + lVar2;
      lVar7 = lVar7 + -1;
    } while (lVar7 != 0);
  }
  return lVar2;
}

