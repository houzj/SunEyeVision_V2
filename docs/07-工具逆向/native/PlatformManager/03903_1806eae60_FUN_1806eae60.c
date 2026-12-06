
void FUN_1806eae60(longlong *param_1,longlong param_2,ulonglong *param_3)

{
  ulonglong *puVar1;
  ulonglong *puVar2;
  code *pcVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  int iVar7;
  ulonglong uVar8;
  ulonglong auStack_38 [2];
  
  iVar7 = 0;
  auStack_38[0] = auStack_38[0] & 0xffffffff00000000;
  param_3[1] = *param_3;
  if (param_2 != param_1[2]) {
    if ((ulonglong)((longlong)(param_3[2] - *param_3) >> 3) <
        (ulonglong)(longlong)*(int *)(param_1[1] + 0x2c)) {
      if (0x1fffffffffffffff < (ulonglong)(longlong)*(int *)(param_1[1] + 0x2c)) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      FUN_1806e1b90(param_3);
    }
    lVar6 = param_1[1];
    if (0 < *(int *)(lVar6 + 0x2c)) {
      do {
        uVar8 = (longlong)iVar7 * 0x90 + *(longlong *)(lVar6 + 0x30);
        auStack_38[0] = uVar8;
        if (*(int *)(uVar8 + 0x40) == 3) {
          iVar5 = (**(code **)(*param_1 + 0x28))(param_1,param_2,uVar8);
          if (0 < iVar5) goto code_r0x0001806eaf21;
        }
        else {
          lVar6 = *(longlong *)(uVar8 + 0x58);
          if (lVar6 == 0) {
            cVar4 = FUN_1806ea900(param_1,param_2,uVar8);
            if (cVar4 != '\0') goto code_r0x0001806eaf21;
          }
          else if (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                           (longlong)
                           (int)((lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x10) + 0x40)) / 0x30)
                           * 4) == *(int *)(uVar8 + 0x38)) {
code_r0x0001806eaf21:
            puVar1 = (ulonglong *)param_3[1];
            if ((auStack_38 < puVar1) && (puVar2 = (ulonglong *)*param_3, puVar2 <= auStack_38)) {
              if (puVar1 == (ulonglong *)param_3[2]) {
                FUN_1806e2490(param_3,1);
              }
              if ((undefined8 *)param_3[1] != (undefined8 *)0x0) {
                *(undefined8 *)param_3[1] =
                     *(undefined8 *)(*param_3 + ((longlong)auStack_38 - (longlong)puVar2 >> 3) * 8);
              }
            }
            else {
              if (puVar1 == (ulonglong *)param_3[2]) {
                FUN_1806e2490(param_3,1);
              }
              if ((ulonglong *)param_3[1] != (ulonglong *)0x0) {
                *(ulonglong *)param_3[1] = uVar8;
              }
            }
            param_3[1] = param_3[1] + 8;
          }
        }
        lVar6 = param_1[1];
        iVar7 = iVar7 + 1;
      } while (iVar7 < *(int *)(lVar6 + 0x2c));
    }
    if (*(int *)((longlong)param_1 + 0x34) != -1) {
      FUN_18072c060(param_2 + *(int *)((longlong)param_1 + 0x34),param_1[1],param_1[9],param_3);
    }
    FUN_1806e7460(*param_3,param_3[1],(longlong)(param_3[1] - *param_3) >> 3,0);
  }
  return;
}

