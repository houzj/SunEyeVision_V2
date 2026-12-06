
undefined1 * FUN_1800a9a20(undefined1 *param_1,longlong param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180006470(param_1,param_2,0,0xffffffffffffffff);
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x20);
  if (*(longlong *)(param_2 + 0x28) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x28) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x20,uVar2);
  *(undefined8 *)(param_1 + 0x30) = 0;
  *(undefined8 *)(param_1 + 0x38) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x30);
  if (*(longlong *)(param_2 + 0x38) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x38) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x30,uVar2);
  *(undefined8 *)(param_1 + 0x40) = 0;
  *(undefined8 *)(param_1 + 0x48) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x40);
  if (*(longlong *)(param_2 + 0x48) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x48) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x40,uVar2);
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x50);
  if (*(longlong *)(param_2 + 0x58) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x58) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x50,uVar2);
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x68) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x60);
  if (*(longlong *)(param_2 + 0x68) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x68) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x60,uVar2);
  *(undefined8 *)(param_1 + 0x70) = 0;
  *(undefined8 *)(param_1 + 0x78) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x70);
  if (*(longlong *)(param_2 + 0x78) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x78) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x70,uVar2);
  *(undefined8 *)(param_1 + 0x80) = 0;
  *(undefined8 *)(param_1 + 0x88) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x80);
  if (*(longlong *)(param_2 + 0x88) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x88) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x80,uVar2);
  return param_1;
}

