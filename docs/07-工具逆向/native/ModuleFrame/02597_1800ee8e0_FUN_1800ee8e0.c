
void FUN_1800ee8e0(longlong param_1)

{
  undefined8 uVar1;
  undefined8 local_res8;
  undefined1 local_res10 [8];
  
  FUN_1800916b0(param_1 + 8);
  local_res8 = *(undefined8 *)(param_1 + 8);
  *(undefined8 *)(param_1 + 0x20) = *(undefined8 *)(param_1 + 0x18);
  FUN_1800705b0(param_1 + 0x18,local_res10,*(undefined8 *)(param_1 + 0x18),0x10,&local_res8);
  *(undefined8 *)(param_1 + 0x30) = 7;
  *(undefined8 *)(param_1 + 0x38) = 8;
  FUN_180091740(param_1 + 0x48);
  local_res8 = *(undefined8 *)(param_1 + 0x48);
  *(undefined8 *)(param_1 + 0x60) = *(undefined8 *)(param_1 + 0x58);
  FUN_1800705b0(param_1 + 0x58,local_res10,*(undefined8 *)(param_1 + 0x58),0x10,&local_res8);
  *(undefined8 *)(param_1 + 0x70) = 7;
  *(undefined8 *)(param_1 + 0x78) = 8;
  FUN_1800917c0(param_1 + 0x88);
  local_res8 = *(undefined8 *)(param_1 + 0x88);
  uVar1 = *(undefined8 *)(param_1 + 0x98);
  *(undefined8 *)(param_1 + 0xa0) = uVar1;
  FUN_1800705b0((undefined8 *)(param_1 + 0x98),local_res10,uVar1,0x10,&local_res8);
  *(undefined8 *)(param_1 + 0xb0) = 7;
  *(undefined8 *)(param_1 + 0xb8) = 8;
  FUN_180091740(param_1 + 200);
  local_res8 = *(undefined8 *)(param_1 + 200);
  uVar1 = *(undefined8 *)(param_1 + 0xd8);
  *(undefined8 *)(param_1 + 0xe0) = uVar1;
  FUN_1800705b0((undefined8 *)(param_1 + 0xd8),local_res10,uVar1,0x10,&local_res8);
  *(undefined8 *)(param_1 + 0xf0) = 7;
  *(undefined8 *)(param_1 + 0xf8) = 8;
  return;
}

