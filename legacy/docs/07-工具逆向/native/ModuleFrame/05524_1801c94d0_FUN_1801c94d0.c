
void FUN_1801c94d0(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  
  uVar9 = 0;
  uVar4 = uVar9;
  uVar8 = uVar9;
  if (0 < *(int *)(param_1 + 0x38)) {
    do {
      lVar1 = *(longlong *)(param_1 + 0x40) + uVar8;
      uVar5 = uVar9;
      uVar7 = uVar9;
      if (0 < *(int *)(lVar1 + 0x1c)) {
        do {
          lVar1 = *(longlong *)(uVar5 + *(longlong *)(lVar1 + 0x20));
          if (*(char *)(lVar1 + 0x44) == '\0') {
            lVar2 = lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x50) + 0x30);
          }
          else if (*(longlong *)(lVar1 + 0x60) == 0) {
            lVar2 = lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x30) + 0x88);
          }
          else {
            lVar2 = lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x60) + 0x80);
          }
          puVar3 = (undefined8 *)(*(int *)(param_2 + (longlong)(int)(lVar2 / 0x90) * 4) + param_3);
          switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
          case 1:
          case 3:
          case 6:
            if (puVar3 != (undefined8 *)0x0) {
              *(undefined4 *)puVar3 = *(undefined4 *)(lVar1 + 0x88);
            }
            break;
          case 2:
          case 4:
          case 5:
            if (puVar3 != (undefined8 *)0x0) {
              *puVar3 = *(undefined8 *)(lVar1 + 0x88);
            }
            break;
          case 7:
            if (puVar3 != (undefined8 *)0x0) {
              *(undefined1 *)puVar3 = *(undefined1 *)(lVar1 + 0x88);
            }
            break;
          case 8:
            if (puVar3 != (undefined8 *)0x0) {
              *(undefined4 *)puVar3 = *(undefined4 *)(*(longlong *)(lVar1 + 0x88) + 0x10);
            }
            break;
          case 9:
            if (puVar3 == (undefined8 *)0x0) {
              uRam0000000000000000 = *(undefined8 *)(lVar1 + 0x88);
            }
            else {
              *puVar3 = 0;
              *puVar3 = *(undefined8 *)(lVar1 + 0x88);
            }
            break;
          case 10:
            if (puVar3 != (undefined8 *)0x0) {
              *puVar3 = 0;
            }
          }
          uVar6 = (int)uVar7 + 1;
          lVar1 = *(longlong *)(param_1 + 0x40) + uVar8;
          uVar5 = uVar5 + 8;
          uVar7 = (ulonglong)uVar6;
        } while ((int)uVar6 < *(int *)(lVar1 + 0x1c));
      }
      uVar6 = (int)uVar4 + 1;
      uVar4 = (ulonglong)uVar6;
      uVar8 = uVar8 + 0x30;
    } while ((int)uVar6 < *(int *)(param_1 + 0x38));
  }
  return;
}

