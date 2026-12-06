
int FUN_1805cb430(undefined8 *param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puStackX_8;
  undefined8 *in_stack_00000038;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar7;
  undefined8 uVar6;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  puStackX_8 = param_1;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uVar6 = CONCAT44(uVar7,0xa39);
    FUN_18057a4b0(uVar3,2,&UNK_1807d3670,&UNK_1807d3690,uVar6);
    uVar7 = (undefined4)((ulonglong)uVar6 >> 0x20);
  }
  puStackX_8 = (undefined8 *)FUN_180746068(0x68,0x180878bb9);
  puVar5 = (undefined8 *)0x0;
  puVar4 = puVar5;
  if (puStackX_8 != (undefined8 *)0x0) {
    puVar4 = (undefined8 *)FUN_1806ad600(puStackX_8);
  }
  if (puVar4 == (undefined8 *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807d23f0,&UNK_1807d3690,CONCAT44(uVar7,0xa42));
    }
  }
  else {
    FUN_1806ac560(param_2,puVar4);
    puVar4 = (undefined8 *)FUN_180746068(0x90,0x180878bb9);
    puStackX_8 = puVar4;
    if (puVar4 != (undefined8 *)0x0) {
      puVar4[1] = 0xffffffffffffffff;
      puVar4[2] = 0;
      puVar4[7] = 0x180879250;
      puVar4[3] = 0;
      *(undefined4 *)(puVar4 + 4) = 1;
      puVar4[8] = 0;
      puVar4[9] = 0;
      *puVar4 = &UNK_1807ec948;
      puVar5 = puVar4 + 10;
      puVar4[0xb] = 0xffffffffffffffff;
      puVar4[0xc] = 0;
      *puVar5 = &UNK_1807ec7e0;
      puVar4[0xe] = 0x180879250;
      puVar4[0xf] = 0x180879250;
      puVar4[0xd] = 0;
      puVar4[0x11] = puVar5;
      puVar4[0x10] = puVar5;
      puVar4[6] = 0;
      puVar4[5] = 0;
      FUN_1806aba90(puVar4 + 7,&UNK_1807d23e4,4);
      puVar5 = puVar4;
    }
    if (puVar5 != (undefined8 *)0x0) {
      FUN_1806ac560(param_2,puVar5);
      iVar2 = FUN_1805c6600();
      if ((((iVar2 == 0) && (iVar2 = FUN_1805d1120(), iVar2 == 0)) &&
          (iVar2 = FUN_1805c69f0(), iVar2 == 0)) &&
         (((iVar2 = FUN_1805caef0(), iVar2 == 0 && (iVar2 = FUN_1805c6ba0(), iVar2 == 0)) &&
          ((iVar2 = FUN_1805cb0e0(), iVar2 == 0 && (iVar2 = FUN_1805d0310(), iVar2 == 0)))))) {
        iVar2 = FUN_1805d1390();
      }
      goto code_r0x0001805cb6c0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807d23b8,&UNK_1807d3690,CONCAT44(uVar7,0xa4c));
      iVar2 = -0x1ffffffd;
      goto code_r0x0001805cb6c0;
    }
  }
  iVar2 = -0x1ffffffd;
code_r0x0001805cb6c0:
  FUN_18059fde0(in_stack_00000038,&puStackX_8,*(undefined8 *)*in_stack_00000038,
                (undefined8 *)*in_stack_00000038);
  __3_YAXPEAX_Z(*in_stack_00000038);
  return iVar2;
}

