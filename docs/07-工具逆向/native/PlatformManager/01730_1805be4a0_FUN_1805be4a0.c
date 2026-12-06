
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805be4a0(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 *param_4,
                  undefined8 *param_5,undefined8 param_6,undefined8 *param_7,undefined8 param_8,
                  undefined4 *param_9)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 *****pppppuVar6;
  undefined1 auStack_888 [32];
  longlong lStack_868;
  undefined4 *puStack_860;
  int *piStack_858;
  undefined4 **ppuStack_850;
  undefined8 uStack_848;
  undefined4 *puStack_838;
  undefined1 auStack_830 [280];
  undefined8 ****appppuStack_718 [3];
  ulonglong uStack_700;
  int aiStack_6f8 [2];
  longlong alStack_6f0 [2];
  undefined1 auStack_6e0 [648];
  undefined4 uStack_458;
  undefined1 auStack_454 [1052];
  ulonglong uStack_38;
  
  uStack_848 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_888;
  if (*param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      lStack_868 = CONCAT44(lStack_868._4_4_,0x94e);
      FUN_18057a4b0(uVar3,4,&UNK_1807c9aa8,&UNK_1807d13c8);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      lStack_868 = CONCAT44(lStack_868._4_4_,0x951);
      FUN_18057a4b0(uVar3,2,&UNK_1807cc1a8,&UNK_1807d13c8);
    }
    FUN_1805b7660();
    func_0x000180746610(auStack_454,0,0x410);
    uStack_458 = 0;
    func_0x000180746610(alStack_6f0,0,0x290);
    aiStack_6f8[0] = 0;
    _snprintf(auStack_6e0,0x3f,&UNK_1807cb88c,&UNK_1807cb8a0);
    puVar4 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      puVar4 = (undefined8 *)*param_4;
    }
    alStack_6f0[(longlong)aiStack_6f8[0] * 10] = (longlong)puVar4;
    alStack_6f0[(longlong)aiStack_6f8[0] * 10 + 1] = param_4[2];
    aiStack_6f8[0] = aiStack_6f8[0] + 1;
    plVar5 = param_7 + 2;
    if (*plVar5 != 0) {
      _snprintf(auStack_6e0 + (longlong)aiStack_6f8[0] * 0x50,0x3f,&UNK_1807cb88c,&UNK_1807cb890);
      if (0xf < (ulonglong)param_7[3]) {
        param_7 = (undefined8 *)*param_7;
      }
      alStack_6f0[(longlong)aiStack_6f8[0] * 10] = (longlong)param_7;
      alStack_6f0[(longlong)aiStack_6f8[0] * 10 + 1] = *plVar5;
      aiStack_6f8[0] = aiStack_6f8[0] + 1;
    }
    plVar5 = param_5 + 2;
    if (*plVar5 != 0) {
      _snprintf(auStack_6e0 + (longlong)aiStack_6f8[0] * 0x50,0x3f,&UNK_1807cb88c,&UNK_1807cc208);
      if (0xf < (ulonglong)param_5[3]) {
        param_5 = (undefined8 *)*param_5;
      }
      alStack_6f0[(longlong)aiStack_6f8[0] * 10] = (longlong)param_5;
      alStack_6f0[(longlong)aiStack_6f8[0] * 10 + 1] = *plVar5;
      aiStack_6f8[0] = aiStack_6f8[0] + 1;
    }
    puStack_838 = (undefined4 *)0x0;
    func_0x000180746610(auStack_830,0,0x118);
    if (param_9 == (undefined4 *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        lStack_868 = CONCAT44(lStack_868._4_4_,0x981);
        FUN_18057a4b0(uVar3,4,&UNK_1807cc240,&UNK_1807d13c8);
      }
    }
    else {
      _snprintf(auStack_830,0x3f,&UNK_1807cb88c,&UNK_1807cb880);
      puStack_838 = param_9;
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        puStack_860 = param_9;
        lStack_868 = CONCAT44(lStack_868._4_4_,0x97d);
        FUN_18057a4b0(uVar3,2,&UNK_1807cc1e8,&UNK_1807d13c8);
      }
    }
    plVar5 = (longlong *)(param_1 + 0x30);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar5 = (longlong *)*plVar5;
    }
    pppppuVar6 = appppuStack_718;
    if (0xf < uStack_700) {
      pppppuVar6 = (undefined8 *****)appppuStack_718[0];
    }
    if ((uRam00000001808793f0 & 1) == 0) {
      uRam00000001808793f0 = uRam00000001808793f0 | 1;
      FUN_18057a640();
      FUN_180745c88(&UNK_18075e4f0);
    }
    ppuStack_850 = &puStack_838;
    piStack_858 = aiStack_6f8;
    puStack_860 = &uStack_458;
    lStack_868 = (longlong)plVar5;
    iVar2 = FUN_18057f230(0x180879400,param_2,pppppuVar6);
    if (iVar2 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        lStack_868 = CONCAT44(lStack_868._4_4_,0x98c);
        FUN_18057a4b0(uVar3,2,&UNK_1807cc290,&UNK_1807d13c8);
      }
    }
    else {
      iVar2 = GetLastError();
      if ((iVar2 == 0x70) && (cVar1 = FUN_18057a5b0(2), cVar1 != '\0')) {
        uVar3 = FUN_18057a310();
        puStack_860 = (undefined4 *)CONCAT44(puStack_860._4_4_,0x70);
        lStack_868 = CONCAT44(lStack_868._4_4_,0x7a5);
        FUN_18057a4b0(uVar3,2,&UNK_1807cadf0,&UNK_1807cadd0);
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        lStack_868 = CONCAT44(lStack_868._4_4_,0x989);
        FUN_18057a4b0(uVar3,4,&UNK_1807cc218,&UNK_1807d13c8);
      }
    }
    if (0xf < uStack_700) {
      __3_YAXPEAX_Z(appppuStack_718[0]);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_888);
  return;
}

