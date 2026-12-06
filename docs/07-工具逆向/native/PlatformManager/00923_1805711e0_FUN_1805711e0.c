
undefined1 *
FUN_1805711e0(undefined8 param_1,undefined1 *param_2,undefined4 param_3,undefined8 param_4)

{
  char *pcVar1;
  char *pcVar2;
  longlong lVar3;
  undefined4 uVar4;
  
  lVar3 = 0;
  uVar4 = 0;
  pcVar1 = (char *)__Winerror_map_std__YAPEBDH_Z(param_3);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  pcVar2 = "unknown error";
  if (pcVar1 != (char *)0x0) {
    pcVar2 = pcVar1;
  }
  *param_2 = 0;
  if (*pcVar2 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (pcVar2[lVar3] != '\0');
  }
  FUN_180577de0(param_2,pcVar2,lVar3,param_4,uVar4);
  return param_2;
}

