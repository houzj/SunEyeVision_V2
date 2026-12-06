
void FUN_18071ab40(undefined8 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  int iVar10;
  longlong lVar11;
  longlong lVar12;
  int iVar13;
  
  *param_1 = &UNK_18076f9d0;
  lVar1 = *(longlong *)(param_1[1] + 0x28);
  if (*(longlong *)((longlong)*(int *)(param_1[1] + 0xc) + (longlong)param_1) != 0) {
    FUN_1806f69a0();
  }
  if (*(int *)(param_1[1] + 0x10) != -1) {
    FUN_18072eaa0((longlong)*(int *)(param_1[1] + 0x10) + (longlong)param_1);
  }
  iVar13 = 0;
  iVar10 = *(int *)(lVar1 + 0x2c);
  if (0 < iVar10) {
    lVar12 = 0;
    lVar11 = 0;
    do {
      lVar9 = *(longlong *)(lVar1 + 0x30) + lVar11;
      lVar8 = *(longlong *)(lVar9 + 0x58);
      if (lVar8 == 0) {
        lVar8 = (longlong)*(int *)(*(longlong *)(param_1[1] + 0x30) + lVar12);
        puVar6 = (undefined8 *)(lVar8 + (longlong)param_1);
        if (*(int *)(lVar9 + 0x40) == 3) {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
          case 1:
          case 2:
          case 3:
          case 4:
          case 5:
          case 6:
          case 7:
          case 8:
            if (((longlong *)puVar6[1] != (longlong *)0x0) && (*(longlong *)puVar6[1] == 0)) {
              func_0x000180745ca0();
            }
            break;
          case 9:
            FUN_180578ae0(puVar6);
            break;
          case 10:
            cVar4 = func_0x0001806e3890(lVar9);
            if (cVar4 == '\0') {
              FUN_1807055d0(puVar6);
            }
            else {
              puVar5 = (undefined8 *)*puVar6;
              uVar7 = 0;
code_r0x00018071adc5:
              (*(code *)*puVar5)(puVar6,uVar7);
            }
          }
        }
        else if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4) == 9) {
          puVar5 = *(undefined8 **)(lVar8 + *(longlong *)(param_1[1] + 0x40));
          puVar3 = (undefined8 *)*puVar6;
          if ((puVar3 != puVar5) && (puVar3 != (undefined8 *)0x0)) {
            if (0xf < (ulonglong)puVar3[3]) {
              func_0x000180745cac(*puVar3);
            }
            puVar3[3] = 0xf;
            puVar3[2] = 0;
            *(undefined1 *)puVar3 = 0;
            func_0x000180745cac(puVar3);
          }
          *puVar6 = puVar5;
        }
        else if ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4) == 10) &&
                (cVar4 = func_0x00018071c470(param_1), cVar4 == '\0')) {
          puVar6 = (undefined8 *)*puVar6;
          goto code_r0x00018071adb8;
        }
      }
      else {
        lVar2 = param_1[1];
        if (*(int *)((longlong)
                     (*(int *)(lVar2 + 8) +
                     (int)((lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x10) + 0x40)) / 0x30) * 4)
                    + (longlong)param_1) == *(int *)(lVar9 + 0x38)) {
          lVar8 = (longlong)
                  *(int *)(*(longlong *)(lVar2 + 0x30) +
                          ((longlong)
                           (int)((lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x10) + 0x40)) / 0x30)
                          + (longlong)iVar10) * 4);
          if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4) == 9) {
            puVar6 = *(undefined8 **)
                      ((longlong)*(int *)(*(longlong *)(lVar2 + 0x30) + lVar12) +
                      *(longlong *)(lVar2 + 0x48));
            puVar5 = *(undefined8 **)(lVar8 + (longlong)param_1);
            if ((puVar5 != puVar6) && (puVar5 != (undefined8 *)0x0)) {
              if (0xf < (ulonglong)puVar5[3]) {
                func_0x000180745cac(*puVar5);
              }
              puVar5[3] = 0xf;
              puVar5[2] = 0;
              *(undefined1 *)puVar5 = 0;
              func_0x000180745cac(puVar5);
            }
            *(undefined8 **)(lVar8 + (longlong)param_1) = puVar6;
          }
          else if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4) == 10) {
            puVar6 = *(undefined8 **)(lVar8 + (longlong)param_1);
code_r0x00018071adb8:
            if (puVar6 != (undefined8 *)0x0) {
              puVar5 = (undefined8 *)*puVar6;
              uVar7 = 1;
              goto code_r0x00018071adc5;
            }
          }
        }
      }
      iVar13 = iVar13 + 1;
      lVar11 = lVar11 + 0x90;
      lVar12 = lVar12 + 4;
      iVar10 = *(int *)(lVar1 + 0x2c);
    } while (iVar13 < iVar10);
  }
  *param_1 = &UNK_18076cc70;
  return;
}

