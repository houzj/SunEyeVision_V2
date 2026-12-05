
undefined8 * FUN_180169160(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 local_res10;
  undefined8 *local_res18;
  undefined1 local_res20 [8];
  
  *param_1 = google::protobuf::_anon_34B4E910::GeneratedMessageFactory::vftable;
  puVar1 = param_1 + 1;
  *puVar1 = 0;
  param_1[2] = 0;
  local_res18 = puVar1;
  uVar3 = FUN_18016d350(puVar1,0,0);
  *puVar1 = uVar3;
  puVar2 = param_1 + 3;
  *puVar2 = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  *(undefined4 *)(param_1 + 8) = 0x3f800000;
  local_res10 = *puVar1;
  param_1[4] = *puVar2;
  FUN_18016d590(puVar2,local_res20,*puVar2,0x10,&local_res10);
  param_1[6] = 7;
  param_1[7] = 8;
  FUN_18016e120(puVar1,0);
  FUN_180193bb0(param_1 + 9);
  puVar1 = param_1 + 10;
  *puVar1 = 0;
  param_1[0xb] = 0;
  local_res18 = puVar1;
  uVar3 = FUN_18016d3b0(puVar1,0,0);
  *puVar1 = uVar3;
  puVar2 = param_1 + 0xc;
  *puVar2 = 0;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  *(undefined4 *)(param_1 + 0x11) = 0x3f800000;
  local_res10 = *puVar1;
  param_1[0xd] = *puVar2;
  FUN_18016d8e0(puVar2,local_res20,*puVar2,0x10,&local_res10);
  param_1[0xf] = 7;
  param_1[0x10] = 8;
  FUN_18016e250(puVar1,0);
  return param_1;
}

