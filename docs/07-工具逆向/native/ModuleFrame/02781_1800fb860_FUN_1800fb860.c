
longlong FUN_1800fb860(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  iVar2 = _Mtx_init(param_1,2,param_3,param_4,0xfffffffffffffffe);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  iVar2 = _Mtx_init(param_1 + 8,2,param_3,param_4,uVar4);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  iVar2 = _Mtx_init(param_1 + 0x10,2,param_3,param_4,uVar4);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  puVar1 = (undefined8 *)(param_1 + 0x20);
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x30) = 0;
  *(undefined8 *)(param_1 + 0x38) = 0;
  *(undefined8 *)(param_1 + 0x40) = 0;
  puVar3 = operator_new(0x10);
  if (puVar3 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = puVar3;
  *puVar3 = 0;
  puVar3[1] = 0;
  *(undefined8 **)*puVar1 = puVar1;
  *(undefined1 *)(param_1 + 0x48) = 0;
  *(undefined4 *)(param_1 + 0x4c) = 0;
  *(undefined1 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x68) = 0;
  iVar2 = _Mtx_init(param_1 + 0x70,2);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  *(undefined8 *)(param_1 + 0x18) = 0;
  return param_1;
}

