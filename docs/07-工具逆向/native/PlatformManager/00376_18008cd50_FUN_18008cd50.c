
void FUN_18008cd50(short *param_1,longlong param_2,undefined4 *param_3)

{
  undefined1 uStack_180;
  undefined4 uStack_17f;
  undefined3 uStack_17b;
  undefined4 uStack_178;
  undefined4 uStack_174;
  undefined4 uStack_170;
  undefined4 uStack_16c;
  undefined4 uStack_168;
  undefined4 uStack_164;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  undefined2 uStack_158;
  undefined2 uStack_156;
  undefined4 auStack_150 [9];
  undefined4 uStack_12c;
  undefined4 uStack_128;
  undefined2 uStack_124;
  undefined4 uStack_120;
  undefined4 uStack_11c;
  undefined4 uStack_118;
  undefined4 uStack_114;
  undefined4 uStack_110;
  undefined4 uStack_10c;
  undefined8 uStack_f8;
  undefined4 uStack_e8;
  undefined2 uStack_e4;
  undefined4 uStack_c0;
  undefined4 uStack_ba;
  undefined4 uStack_a6;
  undefined4 uStack_a2;
  undefined4 uStack_9e;
  undefined4 uStack_9a;
  undefined4 uStack_96;
  undefined2 uStack_92;
  undefined2 uStack_90;
  undefined4 uStack_8e;
  undefined8 uStack_8a;
  undefined4 uStack_82;
  undefined4 uStack_7e;
  undefined4 uStack_7a;
  undefined4 uStack_70;
  undefined4 uStack_6a;
  undefined4 uStack_56;
  undefined4 uStack_52;
  undefined4 uStack_4e;
  undefined4 uStack_4a;
  undefined4 uStack_46;
  undefined2 uStack_42;
  undefined2 uStack_40;
  undefined4 uStack_3e;
  undefined8 uStack_3a;
  undefined4 uStack_32;
  undefined4 uStack_2e;
  undefined4 uStack_2a;
  undefined4 uStack_26;
  undefined4 uStack_22;
  undefined4 uStack_1e;
  short *psStack_18;
  longlong lStack_10;
  undefined4 *puStack_8;
  
  *param_3 = 100;
  psStack_18 = param_1;
  lStack_10 = param_2;
  puStack_8 = param_3;
  if (param_1[1] == 3) {
    if (((*param_1 == 4) || (*param_1 == 5)) || (*param_1 == 3)) {
      func_0x000180746610(&uStack_70,0,0x56);
      func_0x000180746604(&uStack_70,lStack_10 + 0x56,0x56);
      puStack_8[7] = uStack_56;
      puStack_8[1] = uStack_70;
      puStack_8[2] = uStack_6a;
      puStack_8[8] = uStack_52;
      puStack_8[9] = uStack_4e;
      puStack_8[10] = uStack_4a;
      puStack_8[0xb] = uStack_46;
      *(undefined2 *)(puStack_8 + 0xc) = uStack_42;
      *(undefined2 *)((longlong)puStack_8 + 0x32) = uStack_40;
      puStack_8[0xd] = uStack_3e;
      *(undefined8 *)(puStack_8 + 0xe) = uStack_3a;
      puStack_8[0x10] = uStack_32;
      puStack_8[0x11] = uStack_2e;
      puStack_8[0x12] = uStack_2a;
      puStack_8[0x14] = uStack_22;
      puStack_8[0x13] = uStack_26;
      puStack_8[0x15] = uStack_1e;
      puStack_8[0x18] = *(undefined4 *)(lStack_10 + 0x60);
      puStack_8[0x16] = *(undefined4 *)(lStack_10 + 0x58);
      puStack_8[0x17] = *(undefined4 *)(lStack_10 + 0x5c);
    }
    else if ((*param_1 == 0) || (*param_1 == 1)) {
      func_0x000180746610(&uStack_c0,0,0x4a);
      func_0x000180746604(&uStack_c0,lStack_10 + 0x4a,0x4a);
      puStack_8[7] = uStack_a6;
      puStack_8[1] = uStack_c0;
      puStack_8[2] = uStack_ba;
      puStack_8[8] = uStack_a2;
      puStack_8[9] = uStack_9e;
      puStack_8[10] = uStack_9a;
      puStack_8[0xb] = uStack_96;
      *(undefined2 *)(puStack_8 + 0xc) = uStack_92;
      *(undefined2 *)((longlong)puStack_8 + 0x32) = uStack_90;
      puStack_8[0xd] = uStack_8e;
      *(undefined8 *)(puStack_8 + 0xe) = uStack_8a;
      puStack_8[0x10] = uStack_82;
      puStack_8[0x11] = uStack_7e;
      puStack_8[0x12] = uStack_7a;
      puStack_8[0x18] = *(undefined4 *)(lStack_10 + 0x9c);
      puStack_8[0x16] = *(undefined4 *)(lStack_10 + 0x94);
      puStack_8[0x17] = *(undefined4 *)(lStack_10 + 0x98);
    }
    else if (*param_1 == 2) {
      func_0x000180746610(auStack_150,0,0x90);
      func_0x000180746604(auStack_150,lStack_10,0x90);
      puStack_8[7] = auStack_150[0];
      puStack_8[1] = uStack_10c;
      puStack_8[2] = uStack_12c;
      puStack_8[8] = uStack_120;
      puStack_8[9] = uStack_11c;
      puStack_8[10] = uStack_114;
      puStack_8[0xb] = uStack_e8;
      *(undefined2 *)(puStack_8 + 0xc) = uStack_e4;
      *(undefined2 *)((longlong)puStack_8 + 0x32) = uStack_124;
      puStack_8[0xd] = uStack_128;
      *(undefined8 *)(puStack_8 + 0xe) = uStack_f8;
      puStack_8[0x10] = uStack_118;
      puStack_8[0x11] = uStack_110;
      puStack_8[0x12] = uStack_128;
      puStack_8[0x18] = *(undefined4 *)(lStack_10 + 0x9c);
      puStack_8[0x16] = *(undefined4 *)(lStack_10 + 0x94);
      puStack_8[0x17] = *(undefined4 *)(lStack_10 + 0x98);
    }
  }
  else {
    func_0x000180746610(&uStack_180,0,0x2c);
    func_0x000180746604(&uStack_180,lStack_10 + 0x2c,0x2c);
    puStack_8[7] = CONCAT31(uStack_17b,uStack_17f._3_1_);
    puStack_8[1] = uStack_178;
    puStack_8[2] = uStack_17f;
    puStack_8[8] = uStack_174;
    puStack_8[9] = uStack_170;
    puStack_8[10] = uStack_164;
    puStack_8[0xb] = uStack_15c;
    *(undefined2 *)(puStack_8 + 0xc) = uStack_158;
    *(undefined2 *)((longlong)puStack_8 + 0x32) = uStack_156;
    puStack_8[0xd] = uStack_160;
    puStack_8[0x10] = uStack_16c;
    puStack_8[0x11] = uStack_168;
    puStack_8[0x18] = *(undefined4 *)(lStack_10 + 0x60);
    puStack_8[0x16] = *(undefined4 *)(lStack_10 + 0x58);
    puStack_8[0x17] = *(undefined4 *)(lStack_10 + 0x5c);
  }
  return;
}

