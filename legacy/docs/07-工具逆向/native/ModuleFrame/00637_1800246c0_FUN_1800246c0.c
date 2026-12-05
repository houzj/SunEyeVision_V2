
void FUN_1800246c0(longlong param_1,longlong param_2,ulonglong *param_3,char param_4)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong local_res18;
  
  param_3[1] = *param_3;
  if (param_4 == '\0') {
    for (; param_2 != -2; param_2 = (longlong)*(int *)(*(longlong *)(param_1 + 0x390) + param_2 * 4)
        ) {
      plVar1 = (longlong *)param_3[1];
      local_res18 = param_2;
      if ((&local_res18 < plVar1) && (plVar2 = (longlong *)*param_3, plVar2 <= &local_res18)) {
        if (plVar1 == (longlong *)param_3[2]) {
          FUN_1800354f0(param_3,1);
        }
        if ((undefined8 *)param_3[1] != (undefined8 *)0x0) {
          *(undefined8 *)param_3[1] =
               *(undefined8 *)(*param_3 + ((longlong)&local_res18 - (longlong)plVar2 >> 3) * 8);
        }
      }
      else {
        if (plVar1 == (longlong *)param_3[2]) {
          FUN_1800354f0(param_3,1);
        }
        if ((longlong *)param_3[1] != (longlong *)0x0) {
          *(longlong *)param_3[1] = param_2;
        }
      }
      param_3[1] = param_3[1] + 8;
    }
  }
  else {
    for (; param_2 != -2; param_2 = (longlong)*(int *)(*(longlong *)(param_1 + 0x378) + param_2 * 4)
        ) {
      plVar1 = (longlong *)param_3[1];
      local_res18 = param_2;
      if ((&local_res18 < plVar1) && (plVar2 = (longlong *)*param_3, plVar2 <= &local_res18)) {
        if (plVar1 == (longlong *)param_3[2]) {
          FUN_1800354f0(param_3,1);
        }
        if ((undefined8 *)param_3[1] != (undefined8 *)0x0) {
          *(undefined8 *)param_3[1] =
               *(undefined8 *)(*param_3 + ((longlong)&local_res18 - (longlong)plVar2 >> 3) * 8);
        }
      }
      else {
        if (plVar1 == (longlong *)param_3[2]) {
          FUN_1800354f0(param_3,1);
        }
        if ((longlong *)param_3[1] != (longlong *)0x0) {
          *(longlong *)param_3[1] = param_2;
        }
      }
      param_3[1] = param_3[1] + 8;
    }
  }
  return;
}

