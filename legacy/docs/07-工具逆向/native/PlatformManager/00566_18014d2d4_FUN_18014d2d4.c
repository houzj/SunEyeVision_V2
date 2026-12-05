
void FUN_18014d2d4(longlong param_1,longlong param_2)

{
  int iVar1;
  uint uVar2;
  
  LOCK();
  iVar1 = *(int *)(param_2 + 0xc0);
  *(int *)(param_2 + 0xc0) = 0;
  UNLOCK();
  if (iVar1 == *(int *)(param_2 + 0x48)) {
    (**(code **)(param_2 + 0x40))(param_2);
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  if (((uVar2 & 1) != 0) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

