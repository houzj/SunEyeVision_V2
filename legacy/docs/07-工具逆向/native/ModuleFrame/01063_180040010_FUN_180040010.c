
undefined4 *
FUN_180040010(undefined4 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  *param_1 = 0;
  *(undefined8 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 4) = 0;
  uVar2 = FUN_180070470();
  *(undefined8 *)(param_1 + 2) = uVar2;
  iVar1 = _Mtx_init(param_1 + 6,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  *(undefined8 *)(param_1 + 8) = 0;
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined8 *)(param_1 + 0xc) = 0;
  *(undefined8 *)(param_1 + 0x14) = 0xf;
  *(undefined8 *)(param_1 + 0x12) = 0;
  *(undefined1 *)(param_1 + 0xe) = 0;
  FUN_180006300(param_1 + 0xe,&DAT_18021cf35,0,param_4,uVar3);
  return param_1;
}

