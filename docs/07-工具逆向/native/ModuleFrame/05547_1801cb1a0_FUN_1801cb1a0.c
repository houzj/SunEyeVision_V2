
void * FUN_1801cb1a0(void *param_1,longlong param_2,longlong param_3,longlong param_4,
                    longlong param_5,longlong param_6)

{
  size_t _Size;
  void *pvVar1;
  longlong lVar2;
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  void *local_40 [5];
  
  if ((param_4 == 0) || (param_5 == 0)) {
    param_1 = (void *)((longlong)param_1 + param_5 * 8);
  }
  else if ((param_5 < param_4) || (lVar2 = FUN_1801d5b60(param_6), lVar2 < param_4)) {
    lVar2 = FUN_1801d5b60(param_6);
    if (lVar2 < param_5) {
      param_1 = (void *)FUN_1801cde00(param_1,param_2,param_3);
    }
    else {
      local_68 = 0;
      uStack_60 = 0;
      local_58 = 0;
      uStack_50 = 0;
      (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
      local_48 = *(undefined8 *)(param_6 + 0x20);
      FUN_1801ccd50(local_40,param_2,param_3,&local_68);
      if (local_40[0] != (void *)0x0) {
        operator_delete(local_40[0]);
      }
      lVar2 = param_2 - (longlong)param_1 >> 3;
      memmove((void *)(param_3 + lVar2 * -8),param_1,lVar2 * 8);
      pvVar1 = (void *)**(undefined8 **)(param_6 + 0x20);
      _Size = ((*(undefined8 **)(param_6 + 0x20))[1] - (longlong)pvVar1 >> 3) * 8;
      memmove(param_1,pvVar1,_Size);
      param_1 = (void *)(_Size + (longlong)param_1);
    }
  }
  else {
    local_68 = 0;
    uStack_60 = 0;
    local_58 = 0;
    uStack_50 = 0;
    (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
    local_48 = *(undefined8 *)(param_6 + 0x20);
    FUN_1801ccd50(local_40,param_1,param_2,&local_68);
    if (local_40[0] != (void *)0x0) {
      operator_delete(local_40[0]);
    }
    FUN_1801ccd10(param_2,param_3,param_1);
    pvVar1 = (void *)**(undefined8 **)(param_6 + 0x20);
    lVar2 = (*(undefined8 **)(param_6 + 0x20))[1] - (longlong)pvVar1 >> 3;
    param_1 = (void *)(param_3 + lVar2 * -8);
    memmove(param_1,pvVar1,lVar2 * 8);
  }
  return param_1;
}

