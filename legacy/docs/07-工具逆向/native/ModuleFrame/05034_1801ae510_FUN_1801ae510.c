
longlong * FUN_1801ae510(longlong *param_1,longlong *param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  void *pvVar3;
  undefined8 uVar4;
  longlong local_60;
  longlong lStack_58;
  longlong local_50;
  longlong lStack_48;
  longlong local_40;
  longlong local_38;
  longlong local_30;
  longlong local_28;
  undefined8 local_20;
  
  FUN_1801a9560(param_1,&local_40,param_3,param_4,0xfffffffffffffffe);
  if (local_40 == 0) {
    cVar1 = FUN_1801ab5a0(param_1,*param_1 + 1);
    uVar4 = local_20;
    if (cVar1 != '\0') {
      lVar2 = FUN_1801a9560(param_1,&local_40,param_3);
      uVar4 = *(undefined8 *)(lVar2 + 0x20);
    }
    if (param_1[5] == 0) {
      pvVar3 = malloc(0x20);
    }
    else {
      pvVar3 = (void *)FUN_1801a7550(param_1[5],0x20);
    }
    if (pvVar3 != (void *)0x0) {
      *(undefined4 *)((longlong)pvVar3 + 8) = 0;
      FUN_1801a8f60(pvVar3,param_3);
      *(undefined8 *)((longlong)pvVar3 + 0x10) = *(undefined8 *)(param_3 + 0x10);
    }
    FUN_1801ab0c0(param_1,&local_60,uVar4,pvVar3);
    *param_1 = *param_1 + 1;
    *(undefined1 *)(param_2 + 4) = 1;
  }
  else {
    local_60 = local_40;
    lStack_58 = local_38;
    local_50 = local_30;
    lStack_48 = local_28;
    *(undefined1 *)(param_2 + 4) = 0;
  }
  *param_2 = local_60;
  param_2[1] = lStack_58;
  param_2[2] = local_50;
  param_2[3] = lStack_48;
  return param_2;
}

