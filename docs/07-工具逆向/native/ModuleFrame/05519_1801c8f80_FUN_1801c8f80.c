
void FUN_1801c8f80(undefined8 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  int iVar11;
  longlong lVar12;
  longlong lVar13;
  int iVar14;
  
  *param_1 = google::protobuf::DynamicMessage::vftable;
  lVar1 = *(longlong *)(param_1[1] + 0x28);
  if (*(longlong *)((longlong)*(int *)(param_1[1] + 0xc) + (longlong)param_1) != 0) {
    FUN_1801a50f0();
  }
  if (*(int *)(param_1[1] + 0x10) != -1) {
    FUN_1801dc8a0((longlong)*(int *)(param_1[1] + 0x10) + (longlong)param_1);
  }
  iVar14 = 0;
  iVar11 = *(int *)(lVar1 + 0x2c);
  if (0 < iVar11) {
    lVar13 = 0;
    lVar12 = 0;
    do {
      lVar10 = *(longlong *)(lVar1 + 0x30) + lVar12;
      lVar9 = *(longlong *)(lVar10 + 0x58);
      if (lVar9 == 0) {
        lVar9 = (longlong)*(int *)(*(longlong *)(param_1[1] + 0x30) + lVar13);
        puVar7 = (undefined8 *)(lVar9 + (longlong)param_1);
        if (*(int *)(lVar10 + 0x40) == 3) {
          switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4)) {
          case 1:
          case 2:
          case 3:
          case 4:
          case 5:
          case 6:
          case 7:
          case 8:
            plVar3 = (longlong *)puVar7[1];
            if ((plVar3 != (longlong *)0x0) && (*plVar3 == 0)) {
              operator_delete__(plVar3);
            }
            break;
          case 9:
            FUN_18000ecd0(puVar7);
            break;
          case 10:
            cVar5 = FUN_180191e60(lVar10);
            if (cVar5 == '\0') {
              FUN_1801b3dc0(puVar7);
            }
            else {
              puVar6 = (undefined8 *)*puVar7;
              uVar8 = 0;
LAB_1801c9205:
              (*(code *)*puVar6)(puVar7,uVar8);
            }
          }
        }
        else if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 9) {
          puVar6 = *(undefined8 **)(lVar9 + *(longlong *)(param_1[1] + 0x40));
          puVar4 = (undefined8 *)*puVar7;
          if ((puVar4 != puVar6) && (puVar4 != (undefined8 *)0x0)) {
            if (0xf < (ulonglong)puVar4[3]) {
              operator_delete((void *)*puVar4);
            }
            puVar4[3] = 0xf;
            puVar4[2] = 0;
            *(undefined1 *)puVar4 = 0;
            operator_delete(puVar4);
          }
          *puVar7 = puVar6;
        }
        else if ((*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 10) &&
                (cVar5 = FUN_1801ca8b0(param_1), cVar5 == '\0')) {
          puVar7 = (undefined8 *)*puVar7;
          goto LAB_1801c91f8;
        }
      }
      else {
        lVar2 = param_1[1];
        if (*(int *)((longlong)
                     (*(int *)(lVar2 + 8) +
                     (int)((lVar9 - *(longlong *)(*(longlong *)(lVar9 + 0x10) + 0x40)) / 0x30) * 4)
                    + (longlong)param_1) == *(int *)(lVar10 + 0x38)) {
          lVar9 = (longlong)
                  *(int *)(*(longlong *)(lVar2 + 0x30) +
                          ((longlong)
                           (int)((lVar9 - *(longlong *)(*(longlong *)(lVar9 + 0x10) + 0x40)) / 0x30)
                          + (longlong)iVar11) * 4);
          if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 9) {
            puVar7 = *(undefined8 **)
                      ((longlong)*(int *)(*(longlong *)(lVar2 + 0x30) + lVar13) +
                      *(longlong *)(lVar2 + 0x48));
            puVar6 = *(undefined8 **)(lVar9 + (longlong)param_1);
            if ((puVar6 != puVar7) && (puVar6 != (undefined8 *)0x0)) {
              if (0xf < (ulonglong)puVar6[3]) {
                operator_delete((void *)*puVar6);
              }
              puVar6[3] = 0xf;
              puVar6[2] = 0;
              *(undefined1 *)puVar6 = 0;
              operator_delete(puVar6);
            }
            *(undefined8 **)(lVar9 + (longlong)param_1) = puVar7;
          }
          else if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 10) {
            puVar7 = *(undefined8 **)(lVar9 + (longlong)param_1);
LAB_1801c91f8:
            if (puVar7 != (undefined8 *)0x0) {
              puVar6 = (undefined8 *)*puVar7;
              uVar8 = 1;
              goto LAB_1801c9205;
            }
          }
        }
      }
      iVar14 = iVar14 + 1;
      lVar12 = lVar12 + 0x90;
      lVar13 = lVar13 + 4;
      iVar11 = *(int *)(lVar1 + 0x2c);
    } while (iVar14 < iVar11);
  }
  *param_1 = google::protobuf::MessageLite::vftable;
  return;
}

