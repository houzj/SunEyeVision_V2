
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806443f0(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined8 ***pppuVar7;
  undefined1 auStack_318 [32];
  undefined4 uStack_2f8;
  undefined4 uStack_2f0;
  undefined8 uStack_2e8;
  undefined8 **appuStack_2e0 [3];
  ulonglong uStack_2c8;
  undefined2 uStack_2c0;
  undefined6 uStack_2be;
  undefined8 uStack_2b0;
  ulonglong uStack_2a8;
  undefined8 auStack_2a0 [3];
  ulonglong uStack_288;
  uint uStack_278;
  undefined1 auStack_274 [40];
  undefined1 auStack_24c [548];
  ulonglong uStack_28;
  
  uStack_2e8 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_318;
  uStack_278 = 0;
  func_0x000180746610(auStack_274,0,0x24c);
  uVar3 = FUN_1806ab460(&uStack_2c0,param_2);
  FUN_180583510(appuStack_2e0,uVar3,&UNK_1807ca910);
  if (7 < uStack_2a8) {
    __3_YAXPEAX_Z(CONCAT62(uStack_2be,uStack_2c0));
  }
  uStack_2a8 = 7;
  uStack_2b0 = 0;
  uStack_2c0 = 0;
  pppuVar7 = appuStack_2e0;
  if (7 < uStack_2c8) {
    pppuVar7 = (undefined8 ***)appuStack_2e0[0];
  }
  lVar4 = FindFirstFileW(pppuVar7,&uStack_278);
  if (lVar4 == -1) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = GetLastError();
      uVar3 = FUN_18057a310();
      uStack_2f8 = 0xe9;
      uStack_2f0 = uVar2;
      FUN_18057a4b0(uVar3,4,&UNK_1807e41c0,&UNK_1807e41a0);
    }
  }
  else {
    plVar5 = (longlong *)FUN_180746068(0x408,0x180878bb9);
    if (plVar5 == (longlong *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_2f8 = 0xf0;
        FUN_18057a4b0(uVar3,4,&UNK_1807e41f0,&UNK_1807e41a0);
      }
      FindClose(lVar4);
    }
    else {
      func_0x000180746610(plVar5,0,0x408);
      *plVar5 = lVar4;
      _snprintf(plVar5 + 1,0x3ff,&UNK_1807cb88c,param_2);
      if ((uStack_278 & 0x10) == 0) {
        if (((char)uStack_278 < '\0') || ((uStack_278 & 0x20) != 0)) {
          *(undefined4 *)(param_3 + 0x200) = 1;
        }
        else {
          *(undefined4 *)(param_3 + 0x200) = 0;
        }
      }
      else {
        *(undefined4 *)(param_3 + 0x200) = 2;
      }
      puVar6 = (undefined8 *)FUN_1806ab720(auStack_2a0,auStack_24c);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      _snprintf(param_3,0x1ff,&UNK_1807cb88c,puVar6);
      if (0xf < uStack_288) {
        __3_YAXPEAX_Z(auStack_2a0[0]);
      }
    }
  }
  if (7 < uStack_2c8) {
    __3_YAXPEAX_Z(appuStack_2e0[0]);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_318);
  return;
}

