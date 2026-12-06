
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180084498(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_288 [32];
  undefined1 *puStack_268;
  undefined4 uStack_260;
  undefined1 *puStack_258;
  undefined8 uStack_250;
  undefined4 uStack_248;
  undefined1 auStack_244 [12];
  undefined1 uStack_238;
  undefined1 auStack_237 [271];
  undefined1 auStack_128 [272];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_288;
  uStack_248 = 0x1010101;
  uStack_238 = 0;
  func_0x000180746610(auStack_237,0,0x103);
  func_0x0001807466a6(auStack_128,&UNK_1807784c4);
  func_0x0001807466ca(auStack_128,param_1);
  puStack_258 = (undefined1 *)0x0;
  uStack_260 = 0;
  puStack_268 = (undefined1 *)CONCAT44(puStack_268._4_4_,3);
  lVar2 = CreateFileA(auStack_128,0x80000000,1,0);
  if (lVar2 == -1) {
    GetLastError();
  }
  else {
    uStack_250 = 0;
    puStack_258 = auStack_244;
    puStack_268 = &uStack_238;
    uStack_260 = 0x104;
    iVar1 = DeviceIoControl(lVar2,0x170002,&uStack_248,4);
    if (iVar1 == 0) {
      GetLastError();
    }
    else {
      func_0x000180746604(param_2,&uStack_238,6);
    }
    CloseHandle(lVar2);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_288);
  return;
}

