
void FUN_18071bce0(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined4 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  int iVar7;
  uint uVar8;
  longlong lVar10;
  int iVar11;
  longlong lVar12;
  ulonglong uVar13;
  longlong lStackX_8;
  ulonglong uVar9;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x28);
  iVar11 = 0;
  iVar7 = iVar11;
  if (0 < *(int *)(lVar1 + 0x38)) {
    do {
      puVar4 = (undefined4 *)((*(int *)(*(longlong *)(param_1 + 8) + 8) + iVar11) + param_1);
      if (puVar4 != (undefined4 *)0x0) {
        *puVar4 = 0;
      }
      iVar7 = iVar7 + 1;
      iVar11 = iVar11 + 4;
    } while (iVar7 < *(int *)(lVar1 + 0x38));
  }
  iVar7 = *(int *)(*(longlong *)(param_1 + 8) + 0x14);
  if (iVar7 != -1) {
    *(undefined1 *)(iVar7 + param_1) = 0;
  }
  puVar6 = (undefined8 *)(*(int *)(*(longlong *)(param_1 + 8) + 0xc) + param_1);
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
  }
  iVar7 = *(int *)(*(longlong *)(param_1 + 8) + 0x10);
  if ((iVar7 != -1) && (iVar7 + param_1 != 0)) {
    FUN_18072ea50();
  }
  uVar9 = 0;
  if (0 < *(int *)(lVar1 + 0x2c)) {
    lStackX_8 = 0;
    uVar13 = uVar9;
    do {
      lVar10 = *(longlong *)(lVar1 + 0x30) + lStackX_8;
      lVar2 = *(longlong *)(param_1 + 8);
      lVar12 = (longlong)*(int *)(*(longlong *)(lVar2 + 0x30) + uVar13);
      puVar6 = (undefined8 *)(lVar12 + param_1);
      if (*(longlong *)(lVar10 + 0x58) == 0) {
        switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar10 + 0x3c) * 4)) {
        case 1:
        case 3:
        case 6:
          if (*(int *)(lVar10 + 0x40) == 3) {
code_r0x00018071be17:
            if (puVar6 != (undefined8 *)0x0) {
              *puVar6 = 0;
              puVar6[1] = 0;
            }
          }
          else if (puVar6 != (undefined8 *)0x0) {
            *(undefined4 *)puVar6 = *(undefined4 *)(lVar10 + 0x88);
          }
          break;
        case 2:
        case 4:
        case 5:
          if (*(int *)(lVar10 + 0x40) == 3) goto code_r0x00018071be17;
          if (puVar6 != (undefined8 *)0x0) {
            *puVar6 = *(undefined8 *)(lVar10 + 0x88);
          }
          break;
        case 7:
          if (*(int *)(lVar10 + 0x40) == 3) goto code_r0x00018071be17;
          if (puVar6 != (undefined8 *)0x0) {
            *(undefined1 *)puVar6 = *(undefined1 *)(lVar10 + 0x88);
          }
          break;
        case 8:
          if (*(int *)(lVar10 + 0x40) == 3) goto code_r0x00018071be17;
          if (puVar6 != (undefined8 *)0x0) {
            *(undefined4 *)puVar6 = *(undefined4 *)(*(longlong *)(lVar10 + 0x88) + 0x10);
          }
          break;
        case 9:
          if (*(int *)(lVar10 + 0x40) == 3) {
            if (puVar6 != (undefined8 *)0x0) {
              *puVar6 = 0;
              puVar6[1] = 0;
              puVar6[2] = 0;
            }
          }
          else {
            cVar3 = func_0x00018071c470();
            if (cVar3 == '\0') {
              uVar5 = *(undefined8 *)(lVar12 + *(longlong *)(lVar2 + 0x40));
            }
            else {
              uVar5 = *(undefined8 *)(lVar10 + 0x88);
            }
            if (puVar6 == (undefined8 *)0x0) {
              puVar6 = (undefined8 *)0x0;
            }
            else {
              *puVar6 = 0;
            }
            *puVar6 = uVar5;
          }
          break;
        case 10:
          if (*(int *)(lVar10 + 0x40) == 3) {
            cVar3 = func_0x0001806e3890(lVar10);
            if (cVar3 == '\0') {
              if (puVar6 != (undefined8 *)0x0) {
                *puVar6 = 0;
                puVar6[1] = 0;
                puVar6[2] = 0;
              }
            }
            else if (puVar6 != (undefined8 *)0x0) {
              uVar5 = FUN_18071b5b0(*(undefined8 *)(*(longlong *)(param_1 + 8) + 0x18),
                                    *(undefined8 *)(lVar10 + 0x68));
              FUN_1806f9af0(puVar6,uVar5);
            }
          }
          else if (puVar6 != (undefined8 *)0x0) {
            *puVar6 = 0;
          }
        }
      }
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      lStackX_8 = lStackX_8 + 0x90;
      uVar13 = uVar13 + 4;
    } while ((int)uVar8 < *(int *)(lVar1 + 0x2c));
  }
  return;
}

