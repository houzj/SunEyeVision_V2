
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Removing unreachable block (ram,0x00018015ef4e) */

undefined8 * FUN_18015edf0(undefined8 param_1,int param_2,undefined8 *param_3,undefined8 *param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  int iVar6;
  undefined8 *_Memory;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 uStack_10178;
  undefined8 uStack_10170;
  undefined8 uStack_10168;
  undefined8 uStack_10160;
  undefined8 uStack_10158;
  code *pcStack_10150;
  undefined8 uStack_10148;
  undefined8 uStack_10140;
  undefined4 uStack_10138;
  undefined4 uStack_10134;
  undefined8 uStack_10130;
  undefined8 uStack_10128;
  longlong lStack_10120;
  undefined1 auStack_10118 [16];
  undefined4 uStack_10108;
  undefined4 uStack_100a8;
  
  iVar6 = 0;
  uStack_10128 = 0;
  uStack_10130 = 0;
  if (param_4 == (undefined8 *)0x0) {
    FUN_180163cb0(&uStack_10178);
  }
  else {
    uStack_10178 = *param_4;
    uStack_10170 = param_4[1];
    uStack_10168 = param_4[2];
    uStack_10160 = param_4[3];
    uStack_10158 = param_4[4];
    pcStack_10150 = (code *)param_4[5];
    uStack_10148 = param_4[6];
    uStack_10140 = param_4[7];
    uStack_10138 = *(undefined4 *)(param_4 + 8);
    uStack_10134 = *(undefined4 *)((longlong)param_4 + 0x44);
    uStack_10130 = param_4[9];
    uStack_10128 = param_4[10];
  }
  uVar10 = 7;
  if (param_2 == 0) {
    uVar10 = 0xb;
  }
  lStack_10120 = FUN_180163bd0(&uStack_10178,param_1,uVar10);
  if (lStack_10120 != 0) {
    if (param_2 == 1) {
      FUN_180163bf0(&uStack_10178,lStack_10120,0,2);
    }
    FUN_180163c20(&uStack_10178,lStack_10120);
    uStack_10108 = 0;
    uStack_100a8 = 0;
    FUN_18015df90(auStack_10118);
    _Memory = malloc(0x10168);
    if (_Memory != (undefined8 *)0x0) {
      if (param_2 == 2) {
        iVar6 = FUN_18015d300(&uStack_10178);
      }
      if (param_3 != (undefined8 *)0x0) {
        *param_3 = 0;
      }
      if (iVar6 != 0) {
        free(_Memory);
        return (undefined8 *)0x0;
      }
      lVar9 = 0x202;
      puVar4 = &uStack_10178;
      puVar5 = _Memory;
      do {
        puVar8 = puVar5;
        puVar7 = puVar4;
        uVar10 = puVar7[1];
        uVar1 = puVar7[2];
        uVar2 = puVar7[3];
        *puVar8 = *puVar7;
        puVar8[1] = uVar10;
        uVar10 = puVar7[4];
        uVar3 = puVar7[5];
        puVar8[2] = uVar1;
        puVar8[3] = uVar2;
        uVar1 = puVar7[6];
        uVar2 = puVar7[7];
        puVar8[4] = uVar10;
        puVar8[5] = uVar3;
        uVar10 = puVar7[8];
        uVar3 = puVar7[9];
        puVar8[6] = uVar1;
        puVar8[7] = uVar2;
        uVar1 = puVar7[10];
        uVar2 = puVar7[0xb];
        puVar8[8] = uVar10;
        puVar8[9] = uVar3;
        uVar10 = puVar7[0xc];
        uVar3 = puVar7[0xd];
        puVar8[10] = uVar1;
        puVar8[0xb] = uVar2;
        uVar1 = puVar7[0xe];
        uVar2 = puVar7[0xf];
        puVar8[0xc] = uVar10;
        puVar8[0xd] = uVar3;
        puVar8[0xe] = uVar1;
        puVar8[0xf] = uVar2;
        lVar9 = lVar9 + -1;
        puVar4 = puVar7 + 0x10;
        puVar5 = puVar8 + 0x10;
      } while (lVar9 != 0);
      uVar10 = puVar7[0x11];
      uVar1 = puVar7[0x12];
      uVar2 = puVar7[0x13];
      puVar8[0x10] = puVar7[0x10];
      puVar8[0x11] = uVar10;
      uVar10 = puVar7[0x14];
      uVar3 = puVar7[0x15];
      puVar8[0x12] = uVar1;
      puVar8[0x13] = uVar2;
      uVar1 = puVar7[0x16];
      uVar2 = puVar7[0x17];
      puVar8[0x14] = uVar10;
      puVar8[0x15] = uVar3;
      uVar10 = puVar7[0x18];
      uVar3 = puVar7[0x19];
      puVar8[0x16] = uVar1;
      puVar8[0x17] = uVar2;
      uVar1 = puVar7[0x1a];
      uVar2 = puVar7[0x1b];
      puVar8[0x18] = uVar10;
      puVar8[0x19] = uVar3;
      uVar10 = puVar7[0x1c];
      puVar8[0x1a] = uVar1;
      puVar8[0x1b] = uVar2;
      puVar8[0x1c] = uVar10;
      return _Memory;
    }
    (*pcStack_10150)(uStack_10140,lStack_10120);
  }
  return (undefined8 *)0x0;
}

