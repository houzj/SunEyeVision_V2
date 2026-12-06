
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063c7a0(undefined8 *param_1,undefined4 param_2,undefined8 *param_3)

{
  longlong lVar1;
  char *pcVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined1 auStack_2b8 [32];
  undefined4 uStack_298;
  undefined8 *puStack_290;
  undefined8 uStack_288;
  longlong lStack_280;
  undefined8 *puStack_278;
  undefined8 uStack_270;
  undefined8 *puStack_268;
  char *pcStack_260;
  ulonglong uStack_258;
  ulonglong uStack_250;
  char acStack_248 [512];
  ulonglong uStack_48;
  
  uStack_270 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2b8;
  puStack_268 = (undefined8 *)&UNK_1807c9060;
  pcStack_260 = acStack_248;
  uVar5 = 500;
  uStack_250 = 500;
  lVar6 = -1;
  uStack_298 = param_2;
  puStack_290 = param_3;
  puStack_278 = param_1;
  do {
    pcVar2 = pcStack_260;
    uStack_258 = uVar5;
    iVar3 = strerror_s(pcStack_260,uVar5,param_2);
    if (iVar3 == 0) {
      lVar4 = -1;
      do {
        lVar4 = lVar4 + 1;
      } while (pcVar2[lVar4] != '\0');
      if (lVar4 != uVar5 - 1) {
        uStack_288 = *param_3;
        lVar1 = param_3[1];
        lVar4 = param_1[2];
        uVar5 = lVar1 + lVar4;
        lStack_280 = lVar1;
        if ((ulonglong)param_1[3] < uVar5) {
          (**(code **)*param_1)(param_1,uVar5);
        }
        param_1[2] = uVar5;
        memmove(param_1[1] + lVar4,uStack_288,lVar1);
        lVar4 = param_1[2];
        uVar5 = lVar4 + 2;
        if ((ulonglong)param_1[3] < uVar5) {
          (**(code **)*param_1)(param_1,uVar5);
        }
        param_1[2] = uVar5;
        memmove(param_1[1] + lVar4,&UNK_1807e4830,2);
        if (*pcVar2 == '\0') {
          lVar6 = 0;
        }
        else {
          do {
            lVar6 = lVar6 + 1;
          } while (pcVar2[lVar6] != '\0');
        }
        lVar4 = param_1[2];
        uVar5 = lVar6 + lVar4;
        if ((ulonglong)param_1[3] < uVar5) {
          (**(code **)*param_1)(param_1,uVar5);
        }
        param_1[2] = uVar5;
        memmove(param_1[1] + lVar4,pcVar2,lVar6);
        puStack_268 = (undefined8 *)&UNK_1807c9060;
        if (pcStack_260 != acStack_248) {
          __3_YAXPEAX_Z();
        }
code_r0x00018063c994:
        FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2b8);
        return;
      }
    }
    else if (iVar3 != 0x22) {
      puStack_268 = (undefined8 *)&UNK_1807c9060;
      if (pcStack_260 != acStack_248) {
        __3_YAXPEAX_Z();
      }
      uStack_288 = *param_3;
      lStack_280 = param_3[1];
      FUN_18063c650(param_1,param_2,&uStack_288);
      goto code_r0x00018063c994;
    }
    uVar5 = uStack_258 * 2;
    if (uStack_250 < uVar5) {
      (*(code *)*puStack_268)(&puStack_268,uVar5);
    }
  } while( true );
}

