
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180179a00(undefined8 *param_1,longlong param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_128 [32];
  longlong *local_108;
  longlong *local_100;
  undefined8 local_f8;
  undefined1 local_e8 [208];
  ulonglong local_18;
  
  local_f8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  FUN_180169de0(*param_1);
  FUN_1801905a0(param_1[4] + 0x18,&local_108,*(undefined8 *)(param_2 + 0x18));
  lVar2 = 0;
  if (local_108 != local_100) {
    do {
      lVar2 = lVar2 + 1;
      local_108 = (longlong *)*local_108;
    } while (local_108 != local_100);
    if (lVar2 != 0) {
      return 0;
    }
  }
  uVar1 = FUN_180174bf0(local_e8,param_1,param_1[4],param_1[2]);
  lVar2 = FUN_180179640(uVar1,param_2);
  FUN_1801756f0(local_e8);
  if (lVar2 == 0) {
    FUN_180172190(param_1[4] + 0x18,&local_108,*(undefined8 *)(param_2 + 0x18),DAT_1802b1584);
  }
  return lVar2;
}

