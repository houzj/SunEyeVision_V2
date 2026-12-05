
undefined8 *
FUN_1806481e0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  short *psVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined2 auStack_48 [8];
  undefined8 uStack_38;
  undefined8 uStack_30;
  
  puVar4 = (undefined8 *)0x0;
  puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x98);
  puVar3 = puVar4;
  if (puVar2 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = &UNK_1807e45b0;
    puVar3 = puVar2;
    if (puVar2 + 2 != (undefined8 *)0x0) {
      psVar1 = (short *)*param_2;
      uStack_30 = 7;
      uStack_38 = 0;
      auStack_48[0] = 0;
      if (*psVar1 != 0) {
        puVar4 = (undefined8 *)0xffffffffffffffff;
        do {
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        } while (psVar1[(longlong)puVar4] != 0);
      }
      FUN_180582c10(auStack_48,psVar1,puVar4);
      FUN_180649d10(puVar2 + 2,auStack_48,*param_3,*param_4);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180583d90(param_1,puVar3 + 2,puVar3);
  return param_1;
}

