
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180595880(longlong param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4,
                  undefined8 *param_5,longlong param_6,undefined8 *param_7,undefined8 param_8,
                  longlong param_9,undefined4 *param_10)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined1 auStack_888 [32];
  longlong lStack_868;
  undefined4 *puStack_860;
  int *piStack_858;
  undefined4 **ppuStack_850;
  longlong *plStack_848;
  undefined8 uStack_840;
  undefined8 *puStack_838;
  undefined4 *puStack_828;
  undefined1 auStack_820 [280];
  int aiStack_708 [2];
  longlong alStack_700 [2];
  undefined1 auStack_6f0 [648];
  undefined4 uStack_468;
  undefined1 auStack_464 [1052];
  ulonglong uStack_48;
  
  uStack_840 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_888;
  plStack_848 = param_2;
  puStack_838 = param_3;
  if (((*param_2 == 0) || (param_6 == 0)) || (param_9 == 0)) {
    if (0xf < (ulonglong)param_3[3]) {
      __3_YAXPEAX_Z(*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      lStack_868 = CONCAT44(lStack_868._4_4_,0x1e0);
      FUN_18057a4b0(uVar3,2,&UNK_1807cc1a8,&UNK_1807cc1c0);
    }
    func_0x000180746610(auStack_464,0,0x410);
    uStack_468 = 0;
    func_0x000180746610(alStack_700,0,0x290);
    aiStack_708[0] = 0;
    _snprintf(auStack_6f0,0x3f,&UNK_1807cb88c,param_6);
    puVar4 = param_5;
    if (0xf < (ulonglong)param_5[3]) {
      puVar4 = (undefined8 *)*param_5;
    }
    alStack_700[(longlong)aiStack_708[0] * 10] = (longlong)puVar4;
    alStack_700[(longlong)aiStack_708[0] * 10 + 1] = param_5[2];
    aiStack_708[0] = aiStack_708[0] + 1;
    plVar5 = param_7 + 2;
    if (*plVar5 != 0) {
      _snprintf(auStack_6f0 + (longlong)aiStack_708[0] * 0x50,0x3f,&UNK_1807cb88c,&UNK_1807cc208);
      if (0xf < (ulonglong)param_7[3]) {
        param_7 = (undefined8 *)*param_7;
      }
      alStack_700[(longlong)aiStack_708[0] * 10] = (longlong)param_7;
      alStack_700[(longlong)aiStack_708[0] * 10 + 1] = *plVar5;
      aiStack_708[0] = aiStack_708[0] + 1;
    }
    puStack_828 = (undefined4 *)0x0;
    func_0x000180746610(auStack_820,0,0x118);
    if (param_10 == (undefined4 *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        lStack_868 = CONCAT44(lStack_868._4_4_,0x204);
        FUN_18057a4b0(uVar3,4,&UNK_1807cc240,&UNK_1807cc1c0);
      }
    }
    else {
      _snprintf(auStack_820,0x3f,&UNK_1807cb88c,param_9);
      puStack_828 = param_10;
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        puStack_860 = param_10;
        lStack_868 = CONCAT44(lStack_868._4_4_,0x200);
        FUN_18057a4b0(uVar3,2,&UNK_1807cc1e8,&UNK_1807cc1c0);
      }
    }
    plVar5 = (longlong *)(param_1 + 0x30);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar5 = (longlong *)*plVar5;
    }
    puVar4 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar4 = (undefined8 *)*param_3;
    }
    if ((uRam00000001808793f0 & 1) == 0) {
      uRam00000001808793f0 = uRam00000001808793f0 | 1;
      FUN_18057a640();
      FUN_180745c88(&UNK_18075e4f0);
    }
    ppuStack_850 = &puStack_828;
    piStack_858 = aiStack_708;
    puStack_860 = &uStack_468;
    lStack_868 = (longlong)plVar5;
    iVar2 = FUN_18057f230(0x180879400,plStack_848,puVar4);
    if (iVar2 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        lStack_868 = CONCAT44(lStack_868._4_4_,0x20f);
        FUN_18057a4b0(uVar3,2,&UNK_1807cc290,&UNK_1807cc1c0);
      }
      FUN_180577d70(param_3);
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
        lStack_868 = CONCAT44(lStack_868._4_4_,0x20c);
        FUN_18057a4b0(uVar3,4,&UNK_1807cc218,&UNK_1807cc1c0);
      }
      FUN_180577d70(param_3);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_888);
  return;
}

