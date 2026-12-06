
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1801d1d70(longlong param_1,undefined8 param_2)

{
  undefined8 **ppuVar1;
  undefined8 **ppuVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  ulonglong *puVar5;
  undefined8 *puVar6;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [8];
  undefined8 *local_80;
  undefined4 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_68 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  puVar6 = (undefined8 *)0x0;
  local_78 = 0;
  local_70 = param_2;
  puVar3 = operator_new(0x20);
  if (puVar3 != (undefined8 *)0x0) {
    *puVar3 = 0;
    puVar3[1] = 0;
    local_80 = puVar3;
    uVar4 = FUN_1801d5990(puVar3);
    *puVar3 = uVar4;
    puVar3[2] = 0;
    puVar3[3] = 0;
    uVar4 = FUN_1801d5940(puVar3 + 2);
    puVar3[2] = uVar4;
    puVar6 = puVar3;
  }
  local_80 = puVar6;
  puVar5 = (ulonglong *)FUN_1801ce190(param_1 + 0x10,&local_70);
  if (puVar5 == (ulonglong *)0x0) {
    local_88[0] = 0;
    uVar4 = FUN_180193b80(local_60,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                          0x9e);
    local_78 = 1;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: trees: ");
    FUN_180193ca0(local_88,uVar4);
    FUN_180193c40(local_60);
  }
  ppuVar1 = (undefined8 **)puVar5[1];
  if ((&local_80 < ppuVar1) && (ppuVar2 = (undefined8 **)*puVar5, ppuVar2 <= &local_80)) {
    if (ppuVar1 == (undefined8 **)puVar5[2]) {
      FUN_1801d5e70(puVar5,1);
    }
    if ((undefined8 *)puVar5[1] != (undefined8 *)0x0) {
      *(undefined8 *)puVar5[1] =
           *(undefined8 *)(*puVar5 + ((longlong)&local_80 - (longlong)ppuVar2 >> 3) * 8);
    }
  }
  else {
    if (ppuVar1 == (undefined8 **)puVar5[2]) {
      FUN_1801d5e70(puVar5,1);
    }
    if ((undefined8 *)puVar5[1] != (undefined8 *)0x0) {
      *(undefined8 *)puVar5[1] = puVar6;
    }
  }
  puVar5[1] = puVar5[1] + 8;
  return puVar6;
}

