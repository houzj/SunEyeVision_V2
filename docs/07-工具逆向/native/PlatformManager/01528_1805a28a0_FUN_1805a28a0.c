
void FUN_1805a28a0(longlong param_1,longlong param_2,longlong param_3,longlong param_4,
                  longlong param_5,ulonglong param_6)

{
  undefined8 uVar1;
  code *pcVar2;
  
  if (param_1 != param_3) {
    if (0xaaaaaaaaaaaaaa9U - *(longlong *)(param_1 + 8) < param_6) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar2 = (code *)swi(3);
      (*pcVar2)();
      return;
    }
    *(ulonglong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + param_6;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) - param_6;
  }
  **(longlong **)(param_4 + 8) = param_5;
  **(longlong **)(param_5 + 8) = param_2;
  **(longlong **)(param_2 + 8) = param_4;
  uVar1 = *(undefined8 *)(param_2 + 8);
  *(undefined8 *)(param_2 + 8) = *(undefined8 *)(param_5 + 8);
  *(undefined8 *)(param_5 + 8) = *(undefined8 *)(param_4 + 8);
  *(undefined8 *)(param_4 + 8) = uVar1;
  return;
}

