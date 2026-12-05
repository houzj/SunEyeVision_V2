
/* WARNING: Removing unreachable block (ram,0x000180154b8b) */
/* WARNING: Removing unreachable block (ram,0x000180154b91) */

undefined8 *
FUN_180154b00(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 *param_5)

{
  longlong lVar1;
  undefined8 local_58;
  longlong lStack_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = std::_Ref_count_obj<spdlog::async_logger>::vftable;
  if (param_1 + 2 != (undefined8 *)0x0) {
    lStack_50 = param_4[1];
    local_58 = *param_4;
    if (lStack_50 != 0) {
      LOCK();
      *(int *)(lStack_50 + 0xc) = *(int *)(lStack_50 + 0xc) + 1;
      UNLOCK();
    }
    local_48 = *param_3;
    local_40 = param_3[1];
    *param_3 = 0;
    param_3[1] = 0;
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    if (*(char *)*param_2 != '\0') {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (((char *)*param_2)[lVar1] != '\0');
    }
    FUN_180006300(local_38);
    FUN_180154950(param_1 + 2,local_38,&local_48,&local_58,*param_5);
  }
  return param_1;
}

