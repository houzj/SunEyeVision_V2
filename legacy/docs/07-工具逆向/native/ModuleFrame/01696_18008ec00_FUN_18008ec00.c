
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined *
FUN_18008ec00(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((DAT_1802b3dd0 & 1) == 0) {
    DAT_1802b3dd0 = DAT_1802b3dd0 | 1;
    _DAT_1802b3dd8 = 0x101;
    DAT_1802b3dda = 0;
    DAT_1802b3de0 = 0;
    _DAT_1802b3de8 = 0;
    DAT_1802b3de0 = FUN_180079120(&DAT_1802b3de0);
    FUN_1801e5520(&DAT_1802b3df0,0,param_3,param_4,uVar1);
    atexit(FUN_1802030a0);
  }
  return &DAT_1802b3dd8;
}

