
/* WARNING: Removing unreachable block (ram,0x00018064943b) */
/* WARNING: Removing unreachable block (ram,0x000180649441) */

undefined8 *
FUN_1806493b0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 *param_5)

{
  longlong lVar1;
  undefined8 uStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined1 auStack_38 [16];
  undefined8 uStack_28;
  undefined8 uStack_20;
  
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = &UNK_1807e4a98;
  if (param_1 + 2 != (undefined8 *)0x0) {
    lStack_50 = param_4[1];
    uStack_58 = *param_4;
    if (lStack_50 != 0) {
      LOCK();
      *(int *)(lStack_50 + 0xc) = *(int *)(lStack_50 + 0xc) + 1;
      UNLOCK();
    }
    uStack_48 = *param_3;
    uStack_40 = param_3[1];
    *param_3 = 0;
    param_3[1] = 0;
    uStack_20 = 0xf;
    uStack_28 = 0;
    auStack_38[0] = 0;
    if (*(char *)*param_2 != '\0') {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (((char *)*param_2)[lVar1] != '\0');
    }
    FUN_180577de0(auStack_38);
    FUN_180642570(param_1 + 2,auStack_38,&uStack_48,&uStack_58,*param_5);
  }
  return param_1;
}

