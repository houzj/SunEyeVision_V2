// rea decompile_all
// name: FUN_18000b6c0
// address: 0x18000b6c0
// body: available
// range: 0x18000b6c0-0x18000b821 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x00018000b761) */
/* WARNING: Removing unreachable block (ram,0x00018000b778) */
/* WARNING: Removing unreachable block (ram,0x00018000b78f) */
/* WARNING: Removing unreachable block (ram,0x00018000b77f) */
/* WARNING: Removing unreachable block (ram,0x00018000b768) */

bool FUN_18000b6c0(undefined8 param_1,char *param_2,longlong param_3,longlong param_4,
                  longlong *param_5,longlong param_6,longlong param_7,longlong *param_8)

{
  ushort uVar1;
  longlong lVar2;
  int iVar3;
  byte *pbVar4;
  int iVar5;
  byte bVar6;
  
  *param_5 = param_3;
  *param_8 = param_6;
  lVar2 = *param_5;
  while ((lVar2 != param_4 && (*param_8 != param_7))) {
    uVar1 = *(ushort *)*param_5;
    if (0x10ffff < uVar1) {
      return true;
    }
    if (uVar1 < 0x80) {
      bVar6 = (byte)uVar1;
      iVar5 = 0;
    }
    else if (uVar1 < 0x800) {
      iVar5 = 1;
      bVar6 = (byte)(uVar1 >> 6) | 0xc0;
    }
    else {
      iVar5 = 2;
      bVar6 = (byte)(uVar1 >> 0xc) | 0xe0;
    }
    if (*param_2 == '\0') {
      *param_2 = '\x01';
    }
    if (param_7 - *param_8 < (longlong)(iVar5 + 1)) break;
    *param_5 = *param_5 + 2;
    *(byte *)*param_8 = bVar6;
    *param_8 = *param_8 + 1;
    pbVar4 = (byte *)*param_8;
    if (iVar5 != 0) {
      iVar3 = iVar5 * 6;
      do {
        iVar3 = iVar3 + -6;
        iVar5 = iVar5 + -1;
        *pbVar4 = (byte)(uVar1 >> ((byte)iVar3 & 0x1f)) & 0x3f | 0x80;
        *param_8 = *param_8 + 1;
        pbVar4 = (byte *)*param_8;
      } while (0 < iVar5);
    }
    lVar2 = *param_5;
  }
  return param_3 == *param_5;
}

