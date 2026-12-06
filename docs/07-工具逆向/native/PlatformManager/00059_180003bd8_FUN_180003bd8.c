
undefined8 FUN_180003bd8(longlong param_1,uint *param_2,longlong param_3,uint param_4)

{
  undefined8 uVar1;
  int iVar2;
  undefined4 *puVar3;
  ulonglong uVar4;
  uint uVar5;
  longlong lVar6;
  undefined4 auStackX_10 [2];
  uint auStack_38 [2];
  undefined8 *puStack_30;
  
  uVar4 = (ulonglong)param_4;
  if (1 < *param_2) {
    if (param_4 != 0) {
      puVar3 = (undefined4 *)(param_3 + 0x14);
      do {
        *puVar3 = 0;
        puVar3 = puVar3 + 0xe;
        uVar4 = uVar4 - 1;
      } while (uVar4 != 0);
    }
    uVar4 = 0;
    lVar6 = 0;
    if (param_4 != 0) {
      puStack_30 = (undefined8 *)(param_3 + 8);
      do {
        iVar2 = *(int *)(puStack_30 + -1);
        auStackX_10[0] = *(undefined4 *)(puStack_30 + 1);
        uVar1 = *puStack_30;
        if (iVar2 < 8) {
          if (iVar2 == 7) {
            iVar2 = FUN_1800040f0(param_1,*param_2,uVar1,auStackX_10);
            if (iVar2 == 0) {
              iVar2 = FUN_18000681c(uVar1,auStackX_10[0],auStack_38);
              goto code_r0x000180003e7f;
            }
          }
          else if (iVar2 == 2) {
            iVar2 = FUN_180003fc8(param_1,*param_2,uVar1);
            if (iVar2 == 0) {
              iVar2 = FUN_18000673c(uVar1,auStack_38);
code_r0x000180003d48:
              if (iVar2 == 0) {
                *(undefined4 *)(uVar4 * 0x38 + 0x14 + param_3) = 1;
                goto code_r0x000180003d5e;
              }
            }
          }
          else if (iVar2 == 3) {
            iVar2 = func_0x0001800049f8(param_1,*param_2,uVar1);
            if (iVar2 == 0) {
              iVar2 = func_0x000180006bf8(auStackX_10[0],auStack_38);
              goto code_r0x000180003d48;
            }
          }
          else if (iVar2 == 4) {
            iVar2 = FUN_180003a98(param_1,*param_2,uVar1,auStackX_10);
            if (iVar2 == 0) {
              iVar2 = func_0x000180006608(auStackX_10[0],auStack_38);
              goto code_r0x000180003e7f;
            }
          }
          else if (iVar2 == 5) {
            iVar2 = FUN_18000421c(param_1,*param_2,uVar1,auStackX_10);
            if (iVar2 == 0) {
              iVar2 = func_0x000180006928(auStackX_10[0],auStack_38);
              goto code_r0x000180003e7f;
            }
          }
          else {
            if (iVar2 != 6) {
              return 0x10;
            }
            if (((*param_2 == 2) && (*(char *)(lVar6 + param_1) == '\x05')) &&
               (*(char *)(lVar6 + 1 + param_1) == '\0')) {
              *param_2 = 2;
              *(undefined4 *)(uVar4 * 0x38 + 0x14 + param_3) = 1;
              return 0;
            }
          }
        }
        else if (iVar2 == 8) {
          iVar2 = FUN_180003ee4(param_1,*param_2,uVar1,auStackX_10);
          if (iVar2 == 0) {
            iVar2 = FUN_1800066b8(uVar1,auStackX_10[0],auStack_38);
code_r0x000180003e7f:
            if (iVar2 == 0) {
              *(undefined4 *)(uVar4 * 0x38 + 0x14 + param_3) = 1;
              *(undefined4 *)(uVar4 * 0x38 + 0x10 + param_3) = auStackX_10[0];
code_r0x000180003d5e:
              *param_2 = auStack_38[0];
              return 0;
            }
          }
        }
        else if (iVar2 == 9) {
          iVar2 = FUN_18000430c(param_1,*param_2,uVar1,auStackX_10);
          if (iVar2 == 0) {
            iVar2 = FUN_1800069cc(uVar1,auStackX_10[0],auStack_38);
            goto code_r0x000180003e7f;
          }
        }
        else {
          if (iVar2 != 10) {
            if (iVar2 == 0xb) {
              auStack_38[0] = *param_2;
              iVar2 = FUN_180004ab0(param_1,auStack_38,uVar1);
            }
            else {
              if ((iVar2 < 0xd) || (0xf < iVar2)) {
                return 0x10;
              }
              iVar2 = FUN_1800043f0(param_1,*param_2,uVar1,auStackX_10[0],1);
              if (iVar2 != 0) goto code_r0x000180003e83;
              iVar2 = FUN_180006a50(uVar1,auStackX_10[0],auStack_38);
            }
            goto code_r0x000180003d48;
          }
          iVar2 = FUN_180004cf8(param_1,*param_2,uVar1,auStackX_10);
          if (iVar2 == 0) {
            iVar2 = FUN_180006c8c(uVar1,auStackX_10[0],auStack_38);
            goto code_r0x000180003e7f;
          }
        }
code_r0x000180003e83:
        uVar5 = (int)uVar4 + 1;
        uVar4 = (ulonglong)uVar5;
        lVar6 = lVar6 + 1;
        puStack_30 = puStack_30 + 7;
      } while (uVar5 < param_4);
    }
  }
  return 7;
}

