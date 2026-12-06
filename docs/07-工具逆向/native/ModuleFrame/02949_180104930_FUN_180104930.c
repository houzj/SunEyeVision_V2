
void FUN_180104930(longlong param_1,int param_2,undefined4 param_3,char *param_4)

{
  uint *puVar1;
  void *pvVar2;
  longlong lVar3;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar4;
  
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  puVar1 = (uint *)(param_1 + 0x78);
  *(undefined4 *)(param_1 + 0x90) = param_3;
  *(int *)(param_1 + 0x6c) = param_2;
  if ((*puVar1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 0x80));
  }
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  *(undefined8 *)(param_1 + 0x88) = 0;
  pvVar2 = operator_new(1000);
  FUN_180101f50(pvVar2,1000,"Error=%s ErrorID=%d (0x%x) Line number=%d",
                (&PTR_s_XML_SUCCESS_18021acb0)[param_2],CONCAT44(uVar4,param_2),param_2,param_3);
  if (param_4 != (char *)0x0) {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (*(char *)((longlong)pvVar2 + lVar3) != '\0');
    FUN_180101f50(lVar3 + (longlong)pvVar2,1000 - lVar3,&DAT_18022ff24);
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (*(char *)((longlong)pvVar2 + lVar3) != '\0');
    _vsnprintf_s((char *)(lVar3 + (longlong)pvVar2),1000 - lVar3,0xffffffffffffffff,param_4,
                 &stack0x00000028);
  }
  FUN_180101fb0(puVar1,pvVar2);
  operator_delete__(pvVar2);
  return;
}

