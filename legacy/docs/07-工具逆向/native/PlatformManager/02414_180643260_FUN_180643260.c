
void FUN_180643260(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180643980();
  if (lRam00000001809767b8 != 0) {
    CloseHandle();
    lRam00000001809767b8 = 0;
  }
  if (lRam00000001809767b0 != 0) {
    WaitForSingleObject(lRam00000001809767b0,0xffffffff,param_3,param_4,uVar1);
    CloseHandle(lRam00000001809767b0);
    lRam00000001809767b0 = 0;
  }
  if (7 < uRam00000001809767a8) {
    __3_YAXPEAX_Z(CONCAT62(uRam0000000180976792,uRam0000000180976790));
  }
  uRam00000001809767a8 = 7;
  uRam00000001809767a0 = 0;
  uRam0000000180976790 = 0;
  return;
}

