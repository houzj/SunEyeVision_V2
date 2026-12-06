
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180001eb0(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined4 local_a0;
  undefined4 local_98;
  undefined4 local_90;
  undefined4 local_88;
  undefined1 local_78 [4];
  undefined4 local_74;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_70 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_74 = 0;
  FUN_1800024b0();
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  FUN_180006300(&local_68,"Framework.proto",0xf);
  uVar1 = FUN_180191c90();
  lVar2 = FUN_180183970(uVar1,&local_68);
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  if (lVar2 == 0) {
    local_78[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",
                          0x37);
    local_74 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: file != NULL: ");
    FUN_180193ca0(local_78,uVar1);
    FUN_180193c40(local_48);
  }
  DAT_1802b2018 = *(undefined8 *)(lVar2 + 0x50);
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2040 = FUN_18019a010(DAT_1802b2018,DAT_1802b1fb8,&DAT_18021a988,0x10);
  DAT_1802b1fd8 = *(longlong *)(lVar2 + 0x50) + 0xa8;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x38;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2030 = FUN_18019a010(DAT_1802b1fd8,DAT_1802b2050,&DAT_18021b4f0,0x10);
  DAT_1802b2000 = *(longlong *)(lVar2 + 0x50) + 0x150;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x30;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b1fe8 = FUN_18019a010(DAT_1802b2000,DAT_1802b2060,&DAT_18021b1b8,0x10);
  DAT_1802b1fd0 = *(longlong *)(lVar2 + 0x50) + 0x1f8;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x28;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b1ff0 = FUN_18019a010(DAT_1802b1fd0,DAT_1802b1fc0,&DAT_18021a430,0x10);
  DAT_1802b1ff8 = *(longlong *)(lVar2 + 0x50) + 0x2a0;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x58;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2020 = FUN_18019a010(DAT_1802b1ff8,DAT_1802b2048,&DAT_18021a990,0x10);
  DAT_1802b1fe0 = *(longlong *)(lVar2 + 0x50) + 0x348;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x30;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2038 = FUN_18019a010(DAT_1802b1fe0,DAT_1802b1fc8,&DAT_18021a438,0x10);
  DAT_1802b2010 = *(longlong *)(lVar2 + 0x50) + 0x3f0;
  local_88 = 0xffffffff;
  local_90 = 8;
  local_98 = 0x38;
  local_a0 = 0xffffffff;
  local_a8 = 0xffffffff;
  DAT_1802b2028 = FUN_18019a010(DAT_1802b2010,DAT_1802b2058,&DAT_18021b4f0,0x10);
  return;
}

