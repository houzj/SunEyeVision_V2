
int FUN_18073b530(longlong param_1,undefined4 param_2,char *param_3,int param_4)

{
  int iVar1;
  longlong *plVar2;
  
  if (((param_3 != (char *)0x0) && (*param_3 == '1')) && (param_4 == 0x58)) {
    if (param_1 != 0) {
      *(undefined8 *)(param_1 + 0x20) = 0;
      if (*(longlong *)(param_1 + 0x30) == 0) {
        *(undefined8 *)(param_1 + 0x40) = 0;
        *(undefined **)(param_1 + 0x30) = &UNK_18073e430;
      }
      if (*(longlong *)(param_1 + 0x38) == 0) {
        *(undefined **)(param_1 + 0x38) = &UNK_18073e440;
      }
      plVar2 = (longlong *)(**(code **)(param_1 + 0x30))(*(undefined8 *)(param_1 + 0x40),1,0x1bf0);
      if (plVar2 == (longlong *)0x0) {
        iVar1 = -4;
      }
      else {
        *(longlong **)(param_1 + 0x28) = plVar2;
        *plVar2 = param_1;
        plVar2[8] = 0;
        *(undefined4 *)(plVar2 + 1) = 0x3f34;
        iVar1 = FUN_18073b650(param_1,param_2);
        if (iVar1 != 0) {
          (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40),plVar2);
          *(undefined8 *)(param_1 + 0x28) = 0;
        }
      }
      return iVar1;
    }
    return -2;
  }
  return -6;
}

