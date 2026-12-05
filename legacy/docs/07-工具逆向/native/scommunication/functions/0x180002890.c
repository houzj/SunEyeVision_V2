// rea decompile_all
// name: HKR_COMM_GetDevInfo
// address: 0x180002890
// body: available
// range: 0x180002890-0x180002ae8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 HKR_COMM_GetDevInfo(int param_1,undefined4 param_2,undefined4 *param_3)

{
  int iVar1;
  undefined4 uVar2;
  bool bVar3;
  undefined1 auStack_288 [32];
  undefined8 local_268;
  undefined8 uStack_260;
  undefined8 local_258;
  undefined8 uStack_250;
  undefined8 local_248;
  undefined8 uStack_240;
  undefined8 local_238;
  undefined8 uStack_230;
  undefined8 local_228;
  undefined8 uStack_220;
  undefined8 local_218;
  undefined8 uStack_210;
  undefined8 local_208;
  undefined8 uStack_200;
  undefined8 local_1f8;
  undefined8 uStack_1f0;
  undefined8 local_1e8;
  undefined8 uStack_1e0;
  undefined8 local_1d8;
  undefined8 uStack_1d0;
  undefined8 local_1c8;
  undefined8 uStack_1c0;
  undefined8 local_1b8;
  undefined8 uStack_1b0;
  undefined8 local_1a8;
  undefined8 uStack_1a0;
  undefined8 local_198;
  undefined8 uStack_190;
  undefined8 local_188;
  undefined8 uStack_180;
  undefined8 local_178;
  undefined8 uStack_170;
  undefined8 local_168;
  undefined8 uStack_160;
  undefined8 local_158;
  undefined8 uStack_150;
  undefined8 local_148;
  undefined8 uStack_140;
  undefined8 local_138;
  undefined8 uStack_130;
  undefined8 local_128;
  undefined8 uStack_120;
  undefined8 local_118;
  undefined8 uStack_110;
  undefined8 local_108;
  undefined8 uStack_100;
  undefined8 local_f8;
  undefined8 uStack_f0;
  undefined8 local_e8;
  undefined8 uStack_e0;
  undefined8 local_d8;
  undefined8 uStack_d0;
  undefined8 local_c8;
  undefined8 uStack_c0;
  undefined8 local_b8;
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  undefined8 uStack_60;
  ulonglong local_28;
  
                    /* 0x2890  339  HKR_COMM_GetDevInfo */
  local_28 = DAT_18001c000 ^ (ulonglong)auStack_288;
  uVar2 = 0xe0000001;
  if (param_3 != (undefined4 *)0x0) {
    memset(param_3,0,0x284);
    if (param_1 == 0) {
      uVar2 = 0;
      *param_3 = 0;
    }
    else if (param_1 == 1) {
      bVar3 = DAT_18001d6f0 == 0;
      *param_3 = 1;
      if (bVar3) {
        uVar2 = 0xe000000f;
      }
      else {
        memset(&local_268,0,0x240);
        iVar1 = (*DAT_18001d6e0)(param_2,&local_268);
        if (iVar1 == 0) {
          *(undefined8 *)(param_3 + 1) = local_268;
          *(undefined8 *)(param_3 + 3) = uStack_260;
          *(undefined8 *)(param_3 + 5) = local_258;
          *(undefined8 *)(param_3 + 7) = uStack_250;
          *(undefined8 *)(param_3 + 9) = local_248;
          *(undefined8 *)(param_3 + 0xb) = uStack_240;
          *(undefined8 *)(param_3 + 0xd) = local_238;
          *(undefined8 *)(param_3 + 0xf) = uStack_230;
          *(undefined8 *)(param_3 + 0x11) = local_228;
          *(undefined8 *)(param_3 + 0x13) = uStack_220;
          *(undefined8 *)(param_3 + 0x15) = local_218;
          *(undefined8 *)(param_3 + 0x17) = uStack_210;
          *(undefined8 *)(param_3 + 0x19) = local_208;
          *(undefined8 *)(param_3 + 0x1b) = uStack_200;
          *(undefined8 *)(param_3 + 0x1d) = local_1f8;
          *(undefined8 *)(param_3 + 0x1f) = uStack_1f0;
          *(undefined8 *)(param_3 + 0x21) = local_1e8;
          *(undefined8 *)(param_3 + 0x23) = uStack_1e0;
          *(undefined8 *)(param_3 + 0x25) = local_1d8;
          *(undefined8 *)(param_3 + 0x27) = uStack_1d0;
          *(undefined8 *)(param_3 + 0x29) = local_1c8;
          *(undefined8 *)(param_3 + 0x2b) = uStack_1c0;
          *(undefined8 *)(param_3 + 0x2d) = local_1b8;
          *(undefined8 *)(param_3 + 0x2f) = uStack_1b0;
          *(undefined8 *)(param_3 + 0x31) = local_1a8;
          *(undefined8 *)(param_3 + 0x33) = uStack_1a0;
          *(undefined8 *)(param_3 + 0x35) = local_198;
          *(undefined8 *)(param_3 + 0x37) = uStack_190;
          *(undefined8 *)(param_3 + 0x39) = local_188;
          *(undefined8 *)(param_3 + 0x3b) = uStack_180;
          *(undefined8 *)(param_3 + 0x3d) = local_178;
          *(undefined8 *)(param_3 + 0x3f) = uStack_170;
          *(undefined8 *)(param_3 + 0x41) = local_168;
          *(undefined8 *)(param_3 + 0x43) = uStack_160;
          *(undefined8 *)(param_3 + 0x45) = local_158;
          *(undefined8 *)(param_3 + 0x47) = uStack_150;
          *(undefined8 *)(param_3 + 0x49) = local_148;
          *(undefined8 *)(param_3 + 0x4b) = uStack_140;
          *(undefined8 *)(param_3 + 0x4d) = local_138;
          *(undefined8 *)(param_3 + 0x4f) = uStack_130;
          *(undefined8 *)(param_3 + 0x51) = local_128;
          *(undefined8 *)(param_3 + 0x53) = uStack_120;
          *(undefined8 *)(param_3 + 0x55) = local_118;
          *(undefined8 *)(param_3 + 0x57) = uStack_110;
          *(undefined8 *)(param_3 + 0x59) = local_108;
          *(undefined8 *)(param_3 + 0x5b) = uStack_100;
          *(undefined8 *)(param_3 + 0x5d) = local_f8;
          *(undefined8 *)(param_3 + 0x5f) = uStack_f0;
          *(undefined8 *)(param_3 + 0x61) = local_e8;
          *(undefined8 *)(param_3 + 99) = uStack_e0;
          *(undefined8 *)(param_3 + 0x65) = local_d8;
          *(undefined8 *)(param_3 + 0x67) = uStack_d0;
          *(undefined8 *)(param_3 + 0x69) = local_c8;
          *(undefined8 *)(param_3 + 0x6b) = uStack_c0;
          *(undefined8 *)(param_3 + 0x6d) = local_b8;
          *(undefined8 *)(param_3 + 0x6f) = uStack_b0;
          *(undefined8 *)(param_3 + 0x71) = local_a8;
          *(undefined8 *)(param_3 + 0x73) = uStack_a0;
          *(undefined8 *)(param_3 + 0x75) = local_98;
          *(undefined8 *)(param_3 + 0x77) = uStack_90;
          *(undefined8 *)(param_3 + 0x79) = local_88;
          *(undefined8 *)(param_3 + 0x7b) = uStack_80;
          *(undefined8 *)(param_3 + 0x7d) = local_78;
          *(undefined8 *)(param_3 + 0x7f) = uStack_70;
          *(undefined8 *)(param_3 + 0x81) = local_68;
          *(undefined8 *)(param_3 + 0x83) = uStack_60;
          uVar2 = 0;
        }
        else {
          uVar2 = FUN_180006940(iVar1);
        }
      }
    }
  }
  return uVar2;
}

