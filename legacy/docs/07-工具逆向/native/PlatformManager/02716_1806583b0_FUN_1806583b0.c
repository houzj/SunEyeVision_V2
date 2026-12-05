
void FUN_1806583b0(longlong param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong lVar2;
  
  for (; param_3 != param_4; param_3 = (undefined8 *)*param_3) {
    lVar1 = FUN_1805a3ce0();
    lVar2 = *(longlong *)(param_1 + 8);
    if (lVar2 == 0x3fffffffffffffe) {
      lVar2 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    *(longlong *)(param_1 + 8) = lVar2 + 1;
    *(longlong *)(param_2 + 8) = lVar1;
    **(longlong **)(lVar1 + 8) = lVar1;
  }
  return;
}

