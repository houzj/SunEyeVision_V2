// rea decompile_all
// name: FUN_18001ae10
// address: 0x18001ae10
// body: available
// range: 0x18001ae10-0x18001af6f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


bool FUN_18001ae10(undefined8 param_1,char *param_2,longlong param_3,longlong param_4,
                  longlong *param_5,longlong param_6,longlong param_7,longlong *param_8)

{
  byte bVar1;
  longlong lVar2;
  uint uVar3;
  byte *pbVar4;
  int iVar5;
  
  *param_5 = param_3;
  *param_8 = param_6;
  lVar2 = *param_5;
  do {
    if ((lVar2 == param_4) || (*param_8 == param_7)) goto LAB_18001af02;
    pbVar4 = (byte *)*param_5;
    bVar1 = *pbVar4;
    if (bVar1 < 0x80) {
      uVar3 = (uint)bVar1;
      *param_5 = (longlong)(pbVar4 + 1);
    }
    else {
      if (bVar1 < 0xc0) {
        *param_5 = *param_5 + 1;
        return (bool)2;
      }
      uVar3 = (uint)bVar1;
      if (bVar1 < 0xe0) {
        uVar3 = uVar3 & 0x1f;
        iVar5 = 1;
      }
      else if (bVar1 < 0xf0) {
        uVar3 = uVar3 & 0xf;
        iVar5 = 2;
      }
      else if (bVar1 < 0xf8) {
        uVar3 = uVar3 & 7;
        iVar5 = 3;
      }
      else {
        uVar3 = uVar3 & 3;
        iVar5 = 5 - (uint)(bVar1 < 0xfc);
        if (iVar5 == 0) {
          *param_5 = (longlong)(pbVar4 + 1);
          goto LAB_18001aee0;
        }
      }
      if (param_4 - (longlong)pbVar4 < (longlong)(iVar5 + 1)) {
LAB_18001af02:
        return param_3 == *param_5;
      }
      pbVar4 = pbVar4 + 1;
      *param_5 = (longlong)pbVar4;
      for (; 0 < iVar5; iVar5 = iVar5 + -1) {
        bVar1 = *pbVar4;
        if (0x3f < (byte)(bVar1 + 0x80)) {
          return (bool)2;
        }
        pbVar4 = pbVar4 + 1;
        *param_5 = (longlong)pbVar4;
        uVar3 = bVar1 & 0x3f | uVar3 << 6;
      }
    }
LAB_18001aee0:
    if (*param_2 == '\0') {
      *param_2 = '\x01';
    }
    if (0x10ffff < uVar3) {
      return (bool)2;
    }
    *(short *)*param_8 = (short)uVar3;
    *param_8 = *param_8 + 2;
    lVar2 = *param_5;
  } while( true );
}

