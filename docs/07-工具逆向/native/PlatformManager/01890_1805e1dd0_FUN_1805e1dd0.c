
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e1dd0(longlong param_1,undefined4 param_2,undefined8 param_3,int param_4,int *param_5,
                  undefined8 param_6)

{
  longlong lVar1;
  double dVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  int iStack_c0;
  longlong lStack_b8;
  longlong lStack_b0;
  undefined8 uStack_a8;
  longlong lStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  longlong lStack_88;
  undefined4 auStack_80 [2];
  longlong lStack_78;
  longlong lStack_70;
  ulonglong uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_50;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_a8 = param_6;
  auStack_80[0] = 0;
  lStack_78 = 0;
  lStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  lVar1 = param_1 + 0x7d3f8;
  lStack_98 = lVar1;
  lStack_88 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  QueryPerformanceCounter(&lStack_b0);
  QueryPerformanceFrequency(&lStack_b8);
  dVar2 = ((double)lStack_b0 / (double)lStack_b8) * _UNK_1807ee850;
  iVar5 = FUN_1805e1be0(param_1,param_2,param_3,param_5);
  if (iVar5 == 0) {
    lStack_b0 = 0;
    if (*(int *)(param_1 + 0x7d508) == 0) {
      lStack_b0 = func_0x000180745d3c((longlong)(*param_5 + 1),0x180878bb9);
      if (lStack_b0 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_c8 = 0x12c2;
          FUN_18057a4b0(uVar6,4,&UNK_1807d80b8,&UNK_1807d7fa8);
        }
        goto code_r0x0001805e20f3;
      }
      lStack_70 = (longlong)(*param_5 + 1);
      lStack_78 = lStack_b0;
    }
    else {
      auStack_80[0] = 1;
      uStack_60 = CONCAT44(uStack_60._4_4_,300);
    }
    lVar3 = lStack_b0;
    QueryPerformanceCounter(&lStack_b8);
    QueryPerformanceFrequency(&lStack_a0);
    param_4 = param_4 - (int)(((double)lStack_b8 / (double)lStack_a0) * _UNK_1807ee850 - dVar2);
    if (param_4 < 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x12d4;
        iStack_c0 = param_4;
        FUN_18057a4b0(uVar6,4,&UNK_1807d80a0,&UNK_1807d7fa8);
      }
    }
    else {
      do {
        iVar5 = HKR_COMM_Read(*(undefined8 *)(param_1 + 0x10),auStack_80);
        if (iVar5 == 0) {
          if ((*(int *)(param_1 + 0x7d508) == 0) && ((ulonglong)(longlong)*param_5 < uStack_68)) {
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
              uVar6 = FUN_18057a310();
              uStack_c8 = 0x12f3;
              FUN_18057a4b0(uVar6,4,&UNK_1807d8020,&UNK_1807d7fa8);
            }
          }
          else {
            FUN_180577de0(uStack_a8,lStack_78);
          }
          goto code_r0x0001805e20e4;
        }
        param_4 = param_4 + -300;
      } while (0 < param_4);
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x12e3;
        FUN_18057a4b0(uVar6,4,&UNK_1807d8070,&UNK_1807d7fa8);
      }
    }
code_r0x0001805e20e4:
    if (lVar3 != 0) {
      ___V_YAXPEAX_Z(lVar3);
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_c8 = 0x12b6;
      FUN_18057a4b0(uVar6,4,&UNK_1807d7f80,&UNK_1807d7fa8);
    }
  }
code_r0x0001805e20f3:
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_e8);
  return;
}

