
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d2090(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar3 = *(ulonglong *)(param_1 + 0x28);
  if ((uVar3 == 0) || (uVar3 < (ulonglong)(longlong)(*(int *)(param_1 + 0x38) * 2))) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                          0x497);
    uVar1 = FUN_180193d70(uVar1," Outdent() without matching Indent().");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  else {
    uVar3 = uVar3 - 2;
    puVar2 = (undefined8 *)(param_1 + 0x18);
    if (*(ulonglong *)(param_1 + 0x28) < uVar3) {
      FUN_18003b480(puVar2,uVar3 - *(ulonglong *)(param_1 + 0x28),0);
    }
    else {
      *(ulonglong *)(param_1 + 0x28) = uVar3;
      if (0xf < *(ulonglong *)(param_1 + 0x30)) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)((longlong)puVar2 + uVar3) = 0;
    }
  }
  return;
}

