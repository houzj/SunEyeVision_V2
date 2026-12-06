
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014c418(undefined8 param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uStack_1c = 0;
  uStack_2c = 1;
  uStack_30 = 1;
  uStack_38 = 0x7fffffffffffffff;
  uStack_28 = *(undefined8 *)(param_2 + 0x48);
  uStack_20 = 0x7ff;
  uVar3 = FUN_18014c29c();
  iVar1 = FUN_180153264(*(undefined8 *)(param_2 + 0x48),&uStack_38,uVar3);
  if ((iVar1 == -1) && (iVar1 = WSAGetLastError(), iVar1 != 0x3e5)) {
    uVar2 = WSAGetLastError();
    FUN_180148494(param_1,uVar2);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

