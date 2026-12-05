
void FUN_1806e8770(longlong *param_1,longlong param_2,longlong param_3)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined1 *puVar5;
  undefined4 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  longlong lVar12;
  
  if (*(longlong *)(param_3 + 0x50) != param_1[1]) {
    FUN_1806ebf50(param_1[1],param_3,&UNK_180768a08,&UNK_180768940,0);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    func_0x0001807300e0(*(int *)((longlong)param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38)
                       );
    return;
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
    case 1:
    case 8:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 2:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 3:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 4:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 5:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 6:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 7:
      puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
      *puVar6 = 0;
      return;
    case 9:
      lVar8 = func_0x0001806e6830(param_1,param_2,param_3);
      lVar12 = 0;
      iVar1 = *(int *)(lVar8 + 8);
      if (0 < iVar1) {
        lVar2 = *(longlong *)(lVar8 + 0x10);
        do {
          puVar10 = *(undefined8 **)(lVar2 + 8 + lVar12 * 8);
          puVar10[2] = 0;
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          lVar12 = lVar12 + 1;
          *(undefined1 *)puVar10 = 0;
        } while (lVar12 < iVar1);
        *(undefined4 *)(lVar8 + 8) = 0;
      }
      return;
    case 10:
      cVar4 = func_0x0001806e3890(param_3);
      if (cVar4 == '\0') {
        uVar11 = func_0x0001806e6830(param_1,param_2,param_3);
      }
      else {
        uVar11 = func_0x0001806e6830(param_1,param_2,param_3);
        uVar11 = FUN_1806fcda0(uVar11);
      }
      FUN_18072fee0(uVar11);
    }
  }
  else {
    lVar8 = *(longlong *)(param_3 + 0x58);
    if (lVar8 == 0) {
      cVar4 = FUN_1806ea900(param_1,param_2,param_3);
      if (cVar4 != '\0') {
        func_0x0001806e8690(param_1,param_2,param_3);
        switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
        case 1:
          puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar6 = *(undefined4 *)(param_3 + 0x88);
          return;
        case 2:
          puVar10 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar10 = *(undefined8 *)(param_3 + 0x88);
          return;
        case 3:
          puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar6 = *(undefined4 *)(param_3 + 0x88);
          return;
        case 4:
          puVar10 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar10 = *(undefined8 *)(param_3 + 0x88);
          return;
        case 5:
          puVar10 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar10 = *(undefined8 *)(param_3 + 0x88);
          return;
        case 6:
          puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar6 = *(undefined4 *)(param_3 + 0x88);
          return;
        case 7:
          puVar5 = (undefined1 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar5 = *(undefined1 *)(param_3 + 0x88);
          return;
        case 8:
          puVar6 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar6 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
          return;
        case 9:
          puVar10 = (undefined8 *)func_0x0001806e6320(param_1,param_3);
          lVar8 = func_0x0001806e92d0(param_1,param_2);
          puVar7 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
          puVar10 = (undefined8 *)*puVar10;
          if (lVar8 != 0) {
            *puVar7 = puVar10;
            return;
          }
          puVar3 = (undefined8 *)*puVar7;
          if ((puVar3 != puVar10) && (puVar3 != (undefined8 *)0x0)) {
            if (0xf < (ulonglong)puVar3[3]) {
              func_0x000180745cac(*puVar3);
            }
            puVar3[3] = 0xf;
            puVar3[2] = 0;
            *(undefined1 *)puVar3 = 0;
            func_0x000180745cac(puVar3);
            *puVar7 = puVar10;
            return;
          }
          *puVar7 = puVar10;
          return;
        case 10:
          if ((int)param_1[5] != -1) {
            puVar10 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x0001806e8a49. Too many branches */
                    /* WARNING: Treating indirect jump as call */
            (**(code **)(*(longlong *)*puVar10 + 0x30))();
            return;
          }
          lVar8 = func_0x0001806e92d0();
          if (lVar8 == 0) {
            plVar9 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
            puVar10 = (undefined8 *)*plVar9;
            if (puVar10 != (undefined8 *)0x0) {
              (**(code **)*puVar10)(puVar10,1);
            }
          }
          puVar10 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_3);
          *puVar10 = 0;
          return;
        }
      }
    }
    else if (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                     (longlong)
                     (int)((lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x10) + 0x40)) / 0x30) * 4)
             == *(int *)(param_3 + 0x38)) {
                    /* WARNING: Could not recover jumptable at 0x0001806e882c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*param_1 + 0x40))(param_1,param_2);
      return;
    }
  }
  return;
}

