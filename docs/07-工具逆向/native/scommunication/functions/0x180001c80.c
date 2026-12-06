// rea decompile_all
// name: CHKR_CommunicationZeromqDealer::~CHKR_CommunicationZeromqDealer
// address: 0x180001c80
// body: available
// range: 0x180001c80-0x180001c84 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual __cdecl CHKR_CommunicationZeromqDealer::~CHKR_CommunicationZeromqDealer(void)
   __ptr64 */

void __thiscall
CHKR_CommunicationZeromqDealer::~CHKR_CommunicationZeromqDealer
          (CHKR_CommunicationZeromqDealer *this)

{
                    /* 0x1c80  119  ??1CHKR_CommunicationZeromqDealer@@UEAA@XZ
                       0x1c80  120  ??1CHKR_CommunicationZeromqPair@@UEAA@XZ
                       0x1c80  121  ??1CHKR_CommunicationZeromqPub@@UEAA@XZ
                       0x1c80  122  ??1CHKR_CommunicationZeromqPull@@UEAA@XZ
                       0x1c80  123  ??1CHKR_CommunicationZeromqPush@@UEAA@XZ
                       0x1c80  124  ??1CHKR_CommunicationZeromqRep@@UEAA@XZ
                       0x1c80  125  ??1CHKR_CommunicationZeromqReq@@UEAA@XZ
                       0x1c80  126  ??1CHKR_CommunicationZeromqRouter@@UEAA@XZ
                       0x1c80  127  ??1CHKR_CommunicationZeromqStream@@UEAA@XZ
                       0x1c80  128  ??1CHKR_CommunicationZeromqSub@@UEAA@XZ
                       0x1c80  129  ??1CHKR_CommunicationZeromqXPub@@UEAA@XZ
                       0x1c80  130  ??1CHKR_CommunicationZeromqXSub@@UEAA@XZ */
  *(undefined ***)this = CHKR_CommunicationZeromq::vftable;
  if (*(void **)(this + 0x10) != (void *)0x0) {
    free(*(void **)(this + 0x10));
    *(undefined8 *)(this + 0x10) = 0;
  }
  if (*(longlong *)(this + 8) != 0) {
    if (DAT_18001d7f0 != (code *)0x0) {
      (*DAT_18001d7f0)();
    }
    *(undefined8 *)(this + 8) = 0;
  }
  *(undefined8 *)(this + 8) = 0;
  *(undefined8 *)(this + 0x10) = 0;
  *(undefined8 *)(this + 0x18) = 0;
  *(undefined ***)this = CHKR_CommunicationBase::vftable;
  return;
}

