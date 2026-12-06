
longlong FUN_1806acdf0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  lVar1 = __2_YAPEAX_K_Z(0x90);
  if (lVar1 == 0) {
    lVar1 = 0;
  }
  else {
    lVar1 = FUN_1806ac7e0(lVar1,*(longlong *)(param_1 + 0x38) + 0x10,param_3,param_4,uVar2);
  }
  if (lVar1 == 0) {
    lVar1 = 0;
  }
  else {
    FUN_1806acc70(param_1,lVar1);
  }
  return lVar1;
}

